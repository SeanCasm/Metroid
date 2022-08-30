using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using MetroidDX.Player.Gun;
using MetroidDX.Player.PowerUps;

namespace MetroidDX.Player
{
    public class JumpController : MonoBehaviour
    {
        [Header("Jump settings")]
        [SerializeField, Range(.01f, 1f)] float jumpTime = 0.35f;
        [SerializeField, Range(.01f, 100f)] float jumpForce = 88f;
        [SerializeField] float spinOffset;
        [Header("Floor config")]
        [SerializeField] GroundChecker groundChecker;
        [Header("Misc events")]
        [SerializeField] UnityEvent<bool> onScrew;
        private float curSpinOffset = 1, slow2Gravity = 1;
        private Rigidbody2D rb;
        private PlayerStatusBehaviour pStatus;
        private Shinespark shinespark;
        private HandCannon handCannon;
        private PlayerFXHandler playerFX;
        private Animator anim;
        private float jumpTimeCounter;
        public float xInput { get; set; }
        public JumpType jumpType { get; set; } = JumpType.Default;
        public bool onJumpingState { get; set; }
        public void SetGravityJump() => OnJump = OnGravityJump;
        public void SetNormalJump() => OnJump = OnNormalJump;
        private bool airShoot, isJumping, fall, morphSpin, _onSpin;
        private Action OnJump = delegate { };
        public float currentJumpForce { get; set; }
        int[] animatorHash = new int[27];

        public bool IsJumping
        {
            get => isJumping;
            set
            {
                isJumping = value;
                if (isJumping) { groundChecker.OnJumping(); groundChecker.isGrounded = false; }
                else jumpTimeCounter = 0;
            }
        }

        public bool OnSpin
        {
            get => _onSpin;
            set
            {
                _onSpin = value;
                if (value)
                {
                    playerFX.RollJump(jumpType);
                    if (jumpType == JumpType.Screw && pStatus.isStand)
                    {
                        onScrew?.Invoke(true);
                        pStatus.Powered();
                    }
                    curSpinOffset = spinOffset;
                }
                else
                {
                    curSpinOffset = 1;
                    playerFX.StopAudio(jumpType);
                    if (jumpType == JumpType.Screw)
                    {
                        onScrew?.Invoke(false);
                        if (!pStatus.isDamaged)
                            pStatus.Normal();
                    }
                }
                anim.SetBool(animatorHash[9],/*spin jump*/_onSpin && jumpType == JumpType.Default);
                anim.SetBool(animatorHash[13],/*gravity jump*/jumpType == JumpType.Space && _onSpin);
            }
        }
        private void Start()
        {
            OnJump += OnNormalJump;
            jumpTimeCounter = jumpTime;
            currentJumpForce = jumpForce;
            rb = GetComponent<Rigidbody2D>();
            pStatus = ControllerConnector.current.playerStatusBehaviour;
            handCannon = ControllerConnector.current.handCannon;
            shinespark = ControllerConnector.current.shinespark;
            anim = GetComponentInChildren<Animator>();
            playerFX = GetComponentInChildren<PlayerFXHandler>();
            slow2Gravity = 1;
            for (int i = 0; i < anim.parameterCount; i++) animatorHash[i] = Animator.StringToHash(anim.parameters[i].name);
        }
        public void AnimStates()
        {
            anim.SetBool(animatorHash[9],/*spin jump*/_onSpin && jumpType == JumpType.Default);
            anim.SetBool(animatorHash[10],/*airshoot*/(!handCannon.isNormalFire || airShoot) && !groundChecker.isGrounded && !_onSpin);
            anim.SetBool(animatorHash[11],/*jump state*/onJumpingState);
            anim.SetBool(animatorHash[12], fall);
            anim.SetBool(animatorHash[13],/*gravity jump*/(jumpType == JumpType.Space || jumpType == JumpType.Screw) && _onSpin);
        }
        public bool isSpinJumping => OnSpin && !morphSpin;
        public void FirstOnGround()
        {
            morphSpin = IsJumping = airShoot = OnSpin = onJumpingState = fall = false;
        }
        public void SetOnSpin(bool value) => OnSpin = value;
        public void ResetState()
        {
            fall = IsJumping = onJumpingState = OnSpin = airShoot = false;
        }
        public void VelocityInAir(float xVelocity, float slow)
        {
            if (isJumping && jumpTimeCounter > 0f) rb.velocity = Vector2.up * (currentJumpForce * slow) * Time.deltaTime;

            if (onJumpingState) rb.velocity = new Vector2(xVelocity / 2, rb.velocity.y);
            else if (_onSpin || morphSpin) rb.velocity = new Vector2(xVelocity, rb.velocity.y);
        }
        private void OnGravityJump()
        {
            JumpManager(() =>
            {
                if (groundChecker.isGrounded) IsJumping = onJumpingState = true;
                else if (pStatus.isStand) { airShoot = false; OnSpin = true; }
            },
            () =>
            {
                if (pStatus.isStand) OnSpin = IsJumping = true;
                else if (pStatus.isMorphball && groundChecker.isGrounded) morphSpin = IsJumping = true;
            });
            jumpTimeCounter = jumpTime;
        }
        private void OnNormalJump()
        {
            if (groundChecker.isGrounded && !isJumping)
            {
                jumpTimeCounter = jumpTime;
                JumpManager(() => IsJumping = onJumpingState = true,
                () =>
                {
                    if (pStatus.isMorphball) morphSpin = IsJumping = true;
                    else IsJumping = OnSpin = true;
                });
            }
        }
        private void JumpManager(Action idleJump, Action moveJump)
        {
            if (pStatus.isMorphball && groundChecker.isGrounded) playerFX.BallJump();
            if (xInput == 0)
            {
                if (shinespark.isCharged && pStatus.isStand)
                {
                    IsJumping = onJumpingState = true;
                    shinespark.Prepared();
                }
                else idleJump.Invoke();
            }
            else moveJump.Invoke();
        }
        public void JumpCanceled(InputAction.CallbackContext context) => IsJumping = false;
        public void Jump(InputAction.CallbackContext context)
        {
            if (!pStatus.isCrouched)
            {
                OnJump?.Invoke();
                StartCoroutine(nameof(WaitToWallJump));
            }
        }
        /*
           Called at the end of the current frame to solve a issue with the pivot.
       */
        IEnumerator WaitToWallJump()
        {
            yield return new WaitForEndOfFrame();
            if (_onSpin && groundChecker.CheckWallJump(xInput))
            {
                IsJumping = OnSpin = true;
                jumpTimeCounter = jumpTime / 2;
            }
        }
        public void OnShinesparkFull()
        {
            airShoot = onJumpingState = false;
        }
        public void ShootOnAir()
        {
            airShoot = true;
            OnSpin = onJumpingState = false;
        }
        public void OnAir(float spriteCenter, bool aimUpDown, bool angleAim)
        {
            groundChecker.FirstAir(_onSpin, slow2Gravity, spriteCenter);
            CheckFall(aimUpDown, angleAim);

            if (!isJumping)
                return;

            if (groundChecker.GroundOverHead())
            {
                IsJumping = false;
                jumpTimeCounter = 0;
            }

            if (jumpTimeCounter > 0) jumpTimeCounter -= Time.deltaTime;
            else IsJumping = false;
        }
        private void CheckFall(bool aimUpDown, bool angleAim)
        {
            if (!aimUpDown && !angleAim && !isJumping && pStatus.isNormal && !shinespark.isFull
            && handCannon.isNormalFire && !airShoot && !onJumpingState && !_onSpin)
            {
                fall = true;
                return;
            }
            fall = false;
        }
    }
    public enum JumpType
    {
        Space = 0, Screw = 1, Default = 4
    }

}
