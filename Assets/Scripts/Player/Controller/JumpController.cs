using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Events;
using MetroidDX.Player.Habilities;
using MetroidDX.Player.Audio;
namespace MetroidDX.Player
{
    public class JumpController : MonoBehaviour
    {
        [Header("Sticky bomb settings")]
        [SerializeField] float checkRadius;
        [Header("Jump settings")]
        [Tooltip("Time in wall when is player in wall jumping")]
        [SerializeField] float timeInWall = .1f;
        [SerializeField, Range(.01f, 1f)] float jumpTime = 0.35f;
        [SerializeField, Range(1f, 100f)] float jumpForce = 45;
        [Header("Floor config")]
        [SerializeField] float overHeadCheck = .01f, wallDistance, wallEdgeOffset;
        [SerializeField] CapsuleCollider2D capsule;
        [SerializeField] LayerMask groundLayer;
        [SerializeField] GroundChecker groundChecker;
        [Header("Misc events")]
        [SerializeField] UnityEvent<bool> onScrew;
        [SerializeField] UnityEvent<bool> onSticky;
        [Header("References")]
        [SerializeField] PlayerController playerController;
        [SerializeField] Shinespark shineSpark;
        [SerializeField] ControllerAudio controllerAudio;
        private float slow2Gravity = 1;
        private float jumpTimeCounter;
        private Rigidbody2D rb;
        private Animator anim;
        public float xInput { get; set; }
        private bool onSpin => jumpType == JumpType.Spin;
        public bool sticky { get; private set; }
        private bool screwEnable, spaceEnable, isJumping, isFalling, onAirShoot;
        private bool spaceJump => onSpin && spaceEnable && !screwEnable;
        public bool screwAttack => onSpin && screwEnable;
        public JumpType jumpType { get; private set; } = JumpType.None;
        public void SetSpaceJump() => OnJump = OnSpaceJump;
        public void SetNormalJump() => OnJump = OnNormalJump;
        private Action OnJump = delegate { };
        public float currentJumpForce { get; set; }
        private bool groundOverHead
        {
            get
            {
                Debug.DrawRay(capsule.bounds.max, Vector2.up * overHeadCheck, Color.red);
                return Physics2D.Raycast(capsule.bounds.max, Vector2.up, overHeadCheck, groundLayer);
            }
        }
        private bool wallInFront
        {
            get
            {
                RaycastHit2D wallHit = Physics2D.BoxCast(
                    new Vector2(capsule.bounds.center.x + (capsule.size.x / 2) * xInput, capsule.bounds.center.y),
                    new Vector2(wallDistance, capsule.bounds.size.y - wallEdgeOffset), 0f, new Vector2(xInput, 0), wallDistance, groundLayer
                );

                Debug.DrawRay(new Vector2(capsule.bounds.center.x + (capsule.size.x / 2) * xInput, capsule.bounds.center.y), new Vector2(xInput, 0) * wallDistance, Color.yellow);

                return wallHit && Mathf.Round(Vector2.Angle(wallHit.normal, Vector2.up)) == 90;
            }
        }
        private (bool, Vector2) wallBehind
        {
            get
            {
                RaycastHit2D wallHit = Physics2D.BoxCast(
                    new Vector2(capsule.bounds.center.x + (capsule.size.x / 2) * -xInput, capsule.bounds.center.y),
                    new Vector2(wallDistance, capsule.bounds.size.y - wallEdgeOffset), 0f, new Vector2(-xInput, 0), wallDistance, groundLayer
                );

                Debug.DrawRay(new Vector2(capsule.bounds.center.x + (capsule.size.x / 2) * xInput, capsule.bounds.center.y), new Vector2(-xInput, 0) * wallDistance, Color.cyan);

                return (wallHit && Mathf.Round(Vector2.Angle(wallHit.normal, Vector2.up)) == 90, Vector2.right * -xInput);
            }
        }
        public JumpType CurrentJump
        {
            get => jumpType;
            set
            {
                jumpType = value;
                switch (jumpType)
                {
                    case JumpType.Spin:
                        JumpState();
                        if (playerController.onMorphball)
                            controllerAudio.PlayMorphJump();

                        if (screwEnable && !playerController.onMorphball)
                            onScrew?.Invoke(true);

                        onAirShoot = false;
                        break;
                    case JumpType.Default:
                        JumpState();
                        if (playerController.onMorphball)
                            controllerAudio.PlayMorphJump();

                        onAirShoot = false;
                        break;
                    case JumpType.None:
                        jumpTimeCounter = jumpTime;
                        StopCoroutine(nameof(StartJump));
                        onScrew?.Invoke(false);
                        break;
                    case JumpType.WallJump:
                        JumpState();
                        anim.SetTrigger("WallJump");
                        Invoke("StopWallJump", timeInWall);
                        jumpTimeCounter = jumpTime;
                        rb.velocity = new Vector2(rb.velocity.x, 0);
                        onAirShoot = false;
                        break;
                    case JumpType.Aim:
                        if (!onAirShoot)
                        {
                            anim.SetTrigger("DoAirShoot");
                            onAirShoot = true;
                        }
                        break;
                }
                playerController.JumpAnimStates();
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
        }
        private void JumpState()
        {
            if (isJumping)
                return;

            groundChecker.OnAir();
            isJumping = true;
            StartCoroutine(nameof(StartJump));
        }
        public void ChangeJumpForce()
        {
            if (currentJumpForce == jumpForce)
                currentJumpForce = jumpForce * 1.4f;
            else
                currentJumpForce = jumpForce;
        }
        public void DisableSpace()
        {
            spaceEnable = false;
            SetNormalJump();
        }
        public void EnableSpace()
        {
            spaceEnable = true;
            SetSpaceJump();
        }
        public void EnableScrew()
        {
            screwEnable = true;
        }
        public void DisableScrew()
        {
            screwEnable = false;
            onScrew?.Invoke(false);
        }
        public void AnimStates(int[] animatorHash)
        {
            JumpAnimStates(animatorHash);
            anim.SetBool(animatorHash[7], jumpType == JumpType.Aim); /*air shoot*/
            anim.SetBool(animatorHash[9], isFalling && jumpType == JumpType.None);
        }
        private void JumpAnimStates(int[] animatorHash)
        {
            anim.SetBool(animatorHash[6], onSpin && !spaceEnable && !screwAttack); /*spin jump*/
            anim.SetBool(animatorHash[8], jumpType == JumpType.Default);/*jump state*/
            anim.SetBool(animatorHash[10], spaceJump);/*space jump*/
            anim.SetBool(animatorHash[14], screwAttack);/*screw attack*/
        }
        public void FirstOnGround()
        {
            isFalling = isJumping = false;
            CurrentJump = JumpType.None;
        }

        public void ResetState()
        {
            FirstOnGround();
        }
        public void AirMovement(float xVelocity, float slow)
        {
            if (isJumping)
                rb.AddForce(Vector2.up * currentJumpForce * slow, ForceMode2D.Force);
            rb.velocity = new Vector2(xVelocity, rb.velocity.y);
        }
        private void OnSpaceJump()
        {
            jumpTimeCounter = jumpTime;

            JumpHandler(OnIdle, OnMoving);

            void OnIdle()
            {
                if (groundChecker.isGrounded)
                    CurrentJump = JumpType.Default;
            }
            void OnMoving()
            {
                //fix morphball space jump
                if (playerController.onMorphball && !groundChecker.isGrounded)
                    playerController.groundState = GroundState.Stand;

                rb.velocity = Vector2.zero;
                CurrentJump = JumpType.Spin;
            }
        }

        private void OnNormalJump()
        {
            if (groundChecker.isGrounded)
            {
                jumpTimeCounter = jumpTime;
                JumpHandler(OnIdle, OnMoving);
            }

            void OnIdle() => CurrentJump = JumpType.Default;
            void OnMoving() => CurrentJump = JumpType.Spin;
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
            if (playerController.canStickyToWall)
                CheckForWallsToStick();

            StopCoroutine(nameof(WaitWallJumpSecuence));
            OnJump?.Invoke();

            if (onSpin && wallBehind.Item1 && !playerController.onMorphball)
                StartCoroutine(nameof(WaitWallJumpSecuence));
        }
        void StopWallJump() => CurrentJump = JumpType.Spin;
        private void CheckForWallsToStick()
        {
            if (sticky)
            {
                sticky = false;
                playerController.OnStickyToWall(true);
                rb.constraints &= ~RigidbodyConstraints2D.FreezePositionY;
                rb.velocity = new Vector2(rb.velocity.x, -.01f);
                onSticky.Invoke(false);
                return;
            }

            RaycastHit2D raycastHit2D = Physics2D.CircleCast(playerController.transformCenter, checkRadius, Vector2.zero, 0, groundLayer);
            if (raycastHit2D && !sticky)
            {
                FirstOnGround();
                rb.velocity = Vector2.zero;
                rb.constraints |= RigidbodyConstraints2D.FreezePositionY;
                sticky = true;
                playerController.OnStickyToWall(false);
                onSticky.Invoke(true);
            }
        }
        private void OnDrawGizmos()
        {
            Gizmos.DrawSphere(playerController.transformCenter, checkRadius);
        }
        IEnumerator WaitWallJumpSecuence()
        {
            bool behind = false;
            while (onSpin)
            {
                if (wallBehind.Item1 && wallBehind.Item2.x != xInput && xInput != 0)
                    behind = true;
                if (behind)
                    CurrentJump = JumpType.WallJump;

                yield return null;
            }
        }
        IEnumerator StartJump()
        {
            while (jumpTimeCounter > 0)
            {
                jumpTimeCounter -= Time.deltaTime;
                yield return null;
            }
            jumpTimeCounter = 0;
            rb.velocity = Vector2.zero;
            StopJump();
        }
        public void StopJump() => isJumping = false;
        private void OnShinesparkFull()
        {
            isJumping = false;
            CurrentJump = JumpType.None;
        }
        public void TryShootOnAir()
        {
            if (jumpType != JumpType.None)
                CurrentJump = JumpType.Aim;
        }
        public void OnAir(float spriteCenter, float xInput)
        {
            groundChecker.FirstAir(jumpType != JumpType.None, slow2Gravity, spriteCenter);

            if (jumpType == JumpType.None)
                isFalling = true;

            if (xInput != 0 && jumpType == JumpType.Default && playerController.groundState == GroundState.Stand)
                CurrentJump = JumpType.Aim;

            if (groundOverHead && jumpType != JumpType.None)
            {
                StopJump();
                jumpTimeCounter = 0;
            }
        }

    }
    public enum JumpType
    {
        Default, Spin, WallJump, Aim, None
    }
}
