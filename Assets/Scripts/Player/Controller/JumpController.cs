using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Events;
using MetroidDX.Player.Gun;
using MetroidDX.Player.Mechanincs;
using MetroidDX.Events;
using MetroidDX.GameInput;

namespace MetroidDX.Player
{
    public class JumpController : MonoBehaviour
    {
        [Header("Jump settings")]
        [Tooltip("Time in wall when is player in wall jump")]
        [SerializeField] float timeInWall;
        [SerializeField, Range(.01f, 1f)] float jumpTime = 0.35f;
        [SerializeField, Range(.01f, 100f)] float jumpForce = 88f;
        [SerializeField] float wallJumpCheckDistance = .3f;
        [SerializeField] float spinOffset;
        [Header("Floor config")]
        [SerializeField] LayerMask groundLayer;
        [SerializeField] GroundChecker groundChecker;
        [Header("Misc events")]
        [SerializeField] UnityEvent<bool> onScrew;
        [Header("References")]
        [SerializeField] PlayerController playerController;
        [SerializeField] Shinespark shineSpark;
        [SerializeField] HandCannon handCannon;
        private float curSpinOffset = 1, slow2Gravity = 1;
        private Rigidbody2D rb;
        private Animator anim;
        private float jumpTimeCounter, wallJump = 1;
        public float xInput { get; set; }
        public JumpType jumpType { get; private set; } = JumpType.None;
        public void SetGravityJump() => OnJump = OnSpaceJump;
        public void SetNormalJump() => OnJump = OnNormalJump;
        private Action OnJump = delegate { };
        public float currentJumpForce { get; set; }
        int[] animatorHash = new int[1];
        public JumpType CurrentJump
        {
            get => jumpType;
            set
            {
                jumpType = value;
                if (jumpType != JumpType.None)
                {
                    StopCoroutine("StartJump");
                    groundChecker.OnJumping();
                    StartCoroutine("StartJump");
                }
                switch (jumpType)
                {
                    case JumpType.Move:
                        curSpinOffset = spinOffset;
                        break;
                    case JumpType.Screw:
                        curSpinOffset = spinOffset;
                        if (playerController.groundState == GroundState.Stand)
                        {
                            onScrew?.Invoke(true);
                            playerController.status = Status.Powered;
                        }
                        break;
                    case JumpType.Space:
                        curSpinOffset = spinOffset;
                        break;
                    case JumpType.Default:
                        if (playerController.groundState == GroundState.Morphball)
                        {

                        }
                        else
                        {

                        }
                        break;
                    case JumpType.None:
                        jumpTimeCounter = jumpTime;
                        StopCoroutine("StartJump");
                        break;
                }
                // else
                // {
                //     curSpinOffset = 1;
                //     playerFX.StopAudio(jumpType);
                //     if (jumpType == JumpType.Screw)
                //     {
                //         onScrew?.Invoke(false);
                //         if (!pStatus.isDamaged)
                //             pStatus.Normal();
                //     }
                // }
                anim.SetBool(animatorHash[6], jumpType == JumpType.Move); /*spin jump*/
                anim.SetBool(animatorHash[8], jumpType == JumpType.Default);/*jump state*/
                anim.SetBool(animatorHash[10], (jumpType == JumpType.Space || jumpType == JumpType.Screw));/*space jump*/
            }
        }
        private void Start()
        {
            OnJump = OnNormalJump;
            jumpTimeCounter = jumpTime;
            currentJumpForce = jumpForce;
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponentInChildren<Animator>();
            slow2Gravity = 1;
            animatorHash = new int[anim.parameterCount];
            for (int i = 0; i < anim.parameterCount; i++)
                animatorHash[i] = Animator.StringToHash(anim.parameters[i].name);
        }
        public void AnimStates()
        {
            anim.SetBool(animatorHash[6], jumpType == JumpType.Move); /*spin jump*/
            anim.SetBool(animatorHash[7], jumpType != JumpType.None); /*air shoot*/
            anim.SetBool(animatorHash[8], jumpType == JumpType.Default);/*jump state*/
            anim.SetBool(animatorHash[10], (jumpType == JumpType.Space || jumpType == JumpType.Screw));/*space jump*/
        }
        public void FirstOnGround() => CurrentJump = JumpType.None;
        public void ResetState()
        {
            FirstOnGround();
        }
        public void VelocityInAir(float xVelocity, float slow)
        {
            if (jumpTimeCounter > 0 && jumpType != JumpType.None)
                rb.velocity = Vector2.up * currentJumpForce * slow * Time.deltaTime;
            switch (jumpType)
            {
                case JumpType.Move:
                    rb.velocity = new Vector2(xVelocity * slow, rb.velocity.y) * wallJump;
                    break;
                case JumpType.Default:
                    rb.velocity = new Vector2(xVelocity / 1.75f * slow, rb.velocity.y) * wallJump;
                    break;
            }

        }
        private void OnSpaceJump()
        {
            JumpHandler(OnIdle, OnMoving);
            jumpTimeCounter = jumpTime;

            void OnIdle()
            {
                if (groundChecker.isGrounded)
                    CurrentJump = JumpType.Default;
            }
            void OnMoving()
            {
                if (playerController.groundState != GroundState.Morphball)
                    CurrentJump = JumpType.Space;
            }
        }
        private void OnNormalJump()
        {
            if (groundChecker.isGrounded)
            {
                jumpTimeCounter = jumpTime;
                JumpHandler(OnIdle, OnMoving);
            }

            void OnIdle()
            {
                CurrentJump = JumpType.Default;
            }
            void OnMoving()
            {
                CurrentJump = JumpType.Move;
            }
        }
        private void JumpHandler(Action idleJump, Action moveJump)
        {
            if (xInput == 0)
            {
                if (shineSpark.SparkState == SparkSate.Charged
                    && playerController.groundState == GroundState.Stand)
                {
                    idleJump.Invoke();
                    shineSpark.SparkState = SparkSate.Prepared;
                }
                else idleJump.Invoke();
            }
            else
                moveJump.Invoke();
        }
        public void Jump()
        {
            OnJump?.Invoke();
            StartCoroutine(nameof(WaitToWallJump));
        }
        /*
           Called at the end of the current frame to solve a issue with the pivot.
        */
        IEnumerator WaitToWallJump()
        {
            yield return new WaitForEndOfFrame();
            if (jumpType != JumpType.Default &&
            jumpType != JumpType.None && CanWallJump(xInput))
            {
                StopCoroutine(nameof(StartJump));
                anim.SetBool("WallJump", true);
                wallJump = 0.65f;
                yield return new WaitForSeconds(timeInWall);
                wallJump = 1;
                anim.SetBool("WallJump", false);
                jumpTimeCounter = jumpTime;
                StartCoroutine(nameof(StartJump));
            }
        }
        private bool CanWallJump(float xInput)
        {
            if (Physics2D.Raycast(transform.position, Vector2.left, wallJumpCheckDistance, groundLayer) && xInput > 0) return true;
            else if (Physics2D.Raycast(transform.position, Vector2.right, wallJumpCheckDistance, groundLayer) && xInput < 0) return true;
            return false;
        }
        IEnumerator StartJump()
        {
            while (jumpTimeCounter > 0)
            {
                jumpTimeCounter -= Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }
        }
        private void OnShinesparkFull()
        {
            CurrentJump = JumpType.None;
            jumpType = JumpType.None;
        }
        public void TryShootOnAir()
        {
            if (jumpType != JumpType.None)
                anim.SetTrigger("DoAirShoot");
        }
        public void OnAir(float spriteCenter)
        {
            groundChecker.FirstAir(jumpType != JumpType.None, slow2Gravity, spriteCenter);


            if (jumpType == JumpType.None)
                return;

            if (groundChecker.GroundOverHead())
            {
                CurrentJump = JumpType.None;
                jumpTimeCounter = 0;
                return;
            }
        }

    }
    public enum JumpType
    {
        Space = 0, Screw = 1, Default = 4, Move, None
    }
}
