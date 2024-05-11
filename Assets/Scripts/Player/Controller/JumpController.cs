using System.Collections;
using UnityEngine;
using System;
using UnityEngine.Events;
using MetroidDX.Player.Audio;
using UnityEngine.InputSystem;
using MetroidDX.Player.Habilities;

namespace MetroidDX.Player
{
    [RequireComponent(typeof(LinearInterpolation))]
    public class JumpController : MonoBehaviour, Ix
    {
        [Header("Sticky bomb settings")]
        [SerializeField] float checkRadius;
        [Header("Jump settings")]
        [Tooltip("Time on wall when player is wall jumping")]
        [SerializeField, Range(.01f, 1f)] float jumpTilesDistance = .64f;
        [SerializeField, Range(.01f, 1f)] float jumpTime = .25f;
        [SerializeField] float dashForce = 10, dashingTime = .25f;
        [SerializeField, Range(-5, -1)] float fallingMaxSpeed = -2;
        [Header("Floor config")]
        [SerializeField] float wallDistance, wallEdgeOffset;
        [SerializeField] CapsuleCollider2D capsule;
        [SerializeField] AnimationCurve jumpCurve;
        [SerializeField] LayerMask groundLayer;
        [SerializeField] GroundChecker groundChecker;
        [Header("Misc events")]
        public UnityEvent<bool> onScrew;
        [SerializeField] UnityEvent onDashStart;
        [SerializeField] UnityEvent<bool> onSticky;
        [Header("References")]
        [SerializeField] PlayerController playerController;
        [SerializeField] Shinespark shineSpark;
        [SerializeField] ControllerAudio controllerAudio;
        [SerializeField] SpaceJump spaceJump;
        private LinearInterpolation linearInerpolation;
        private float currentJumpTilesDistance;
        private Rigidbody2D rb;
        private Animator anim;
        public float XInput { get; set; }
        public bool IsSlowed { get; set; }
        private bool IsSpinJumping => JumpType == JumpType.Moving;
        private bool firstAir;
        public bool IsAirShooting { get; set; }
        public bool Sticky { get; private set; }
        public bool IsFalling { get; set; }
        public bool FirstSpaceJump { get; set; }
        public bool IsScrewLocked { get; set; }
        public bool IsSpaceLocked { get; set; }
        public bool CanJump { get; set; } = true;
        public bool IsJumping { get; set; }
        private bool screwEnable, spaceEnable, dashEnable;
        private bool SpaceJump => IsSpinJumping && spaceEnable && !screwEnable && !IsSpaceLocked;
        private bool ScrewAttack => IsSpinJumping && screwEnable && !IsScrewLocked;
        public JumpType JumpType { get; private set; } = JumpType.None;
        private DashState dashState = DashState.Waiting;
        public void SetSpaceJump() => OnJump = OnSpaceJump;
        public void SetNormalJump() => OnJump = OnNormalJump;
        private Action OnJump = delegate { };
        private byte dashFactor = 1;
        private Coroutine jumpRoutine;
        private int spin = Animator.StringToHash("Spin");
        private int idleJump = Animator.StringToHash("IdleJump");
        private int fall = Animator.StringToHash("Fall");
        private int space = Animator.StringToHash("SpaceJump");
        private int screw = Animator.StringToHash("Screw");
        private (bool canWalljump, Vector2 direction) HaveWallBehind
        {
            get
            {
                RaycastHit2D wallHit = Physics2D.BoxCast(
                    new Vector2(capsule.bounds.center.x + capsule.size.x / 2 * -XInput, capsule.bounds.center.y),
                    new Vector2(wallDistance, capsule.bounds.size.y - wallEdgeOffset), 0f, new Vector2(-XInput, 0), wallDistance, groundLayer
                );

                return (wallHit && Mathf.Round(Vector2.Angle(wallHit.normal, Vector2.up)) == 90, Vector2.right * -XInput);
            }
        }

        public float CurrentGravityForce { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public void SetJump(JumpType jumpType)
        {
            this.JumpType = jumpType;
            if (jumpRoutine != null)
                StopCoroutine(jumpRoutine);
            switch (jumpType)
            {
                case JumpType.Moving:
                    OnSpin();
                    break;
                case JumpType.Default:
                    JumpState();
                    if (playerController.IsMorphballed)
                        controllerAudio.PlayMorphJump();
                    break;
                case JumpType.None:
                    onScrew?.Invoke(false);
                    break;
                case JumpType.WallJump:
                    OnWallJump();
                    break;
                case JumpType.Dash:
                    OnDash();
                    break;
            }
        }
        private void Start()
        {
            OnJump = OnNormalJump;
            currentJumpTilesDistance = jumpTilesDistance;
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponentInChildren<Animator>();
            linearInerpolation = GetComponent<LinearInterpolation>();
        }
        private void OnWallJump()
        {
            anim.SetTrigger("WallJump");
            rb.velocity = Vector2.zero;
            StartCoroutine(nameof(StopWallJump));
            JumpState();
        }
        private void OnSpin()
        {
            JumpState();

            if (playerController.IsMorphballed)
                controllerAudio.PlayMorphJump();
        }

        public void LoadDash() => dashState = DashState.Waiting;
        private void JumpState()
        {
            if (!firstAir)
            {
                rb.position = new Vector2(transform.position.x, transform.position.y + .08f);
                firstAir = true;
            }
            groundChecker.FirstAir();
            IsJumping = true;
            jumpRoutine = StartCoroutine(StartJump());
        }
        public void ChangeJumpForce(bool selected)
        {
            currentJumpTilesDistance = selected ? jumpTilesDistance + .48f : jumpTilesDistance;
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
        public void SetSpaceFromAnimatorState(bool enable)
        {
            if (spaceEnable)
                FirstSpaceJump = enable;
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
        public void AnimStates(Animator anim, bool isAiming, bool onMorphball)
        {
            anim.SetBool(spin, IsSpinJumping && !spaceEnable);
            anim.SetBool(idleJump, JumpType == JumpType.Default);
            anim.SetBool(space, SpaceJump);
            anim.SetBool(screw, ScrewAttack && !IsAirShooting && !isAiming && !onMorphball);
            anim.SetBool(fall, IsFalling);
        }
        public void OnLandGround()
        {
            SetGround();
            controllerAudio.PlayLand();
        }
        private void SetGround()
        {
            IsAirShooting = FirstSpaceJump = IsFalling = IsJumping = firstAir = false;
            SetJump(JumpType.None);
        }

        public void ResetState()
        {
            SetGround();
            CancelStickyMorph();
        }
        public void EnableDash() => dashEnable = true;
        public void DisableDash() => dashEnable = false;
        public void OnJumpStart(InputAction.CallbackContext context)
        {
            if (!CanJump)
                return;

            if (context.started)
            {
                playerController.CancelMoonWalkingOnJump();

                if (playerController.IsStanUp || playerController.IsMorphballed)
                    Jump();
            }
        }
        public void OnJumpCancel(InputAction.CallbackContext context)
        {
            if (!CanJump)
                return;

            if (context.canceled && !playerController.IsCrouched)
                StartCoroutine(nameof(CancelJumpDelay));
        }
        public Vector2 AirMovement(float xVelocity)
        {
            return new Vector2(xVelocity * dashFactor, rb.velocity.y);
        }
        private IEnumerator StartJump()
        {
            float currentY = rb.position.y;
            float elapsedTime = 0;
            float target = currentY + currentJumpTilesDistance;
            while (elapsedTime < jumpTime && IsJumping)
            {
                float y = Mathf.Lerp(currentY, target, jumpCurve.Evaluate(elapsedTime / jumpTime));
                rb.velocity = new(rb.velocity.x, 0);
                rb.position = new Vector2(rb.position.x, y);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            StopJump();
        }
        private IEnumerator CancelJumpDelay()
        {
            yield return new WaitForSeconds(.1f);
            StopJump();
        }
        private void OnSpaceJump()
        {
            if (IsSpaceLocked)
                return;

            JumpHandler(OnIdle, OnMoving);
            spaceJump.UpdateCount();
            void OnIdle()
            {
                if (groundChecker.isGrounded)
                    SetJump(JumpType.Default);

            }
            void OnMoving()
            {
                //fixs morphball space jump
                if (playerController.IsMorphballed && !groundChecker.isGrounded)
                    playerController.GroundState = GroundState.Stand;

                if (groundChecker.isGrounded && !FirstSpaceJump)
                {
                    rb.velocity = Vector2.zero;
                    SetJump(JumpType.Moving);
                }
                else if (FirstSpaceJump)
                {
                    rb.velocity = Vector2.zero;
                    SetJump(JumpType.Moving);
                }
            }
        }
        private void OnNormalJump()
        {
            if (groundChecker.isGrounded)
            {
                JumpHandler(OnIdle, OnMoving);
            }

            void OnIdle() => SetJump(JumpType.Default);
            void OnMoving() => SetJump(JumpType.Moving);
        }
        private void OnDash()
        {
            dashState = DashState.Dashing;
            IsJumping = false;
            dashFactor = 0;
            onDashStart?.Invoke();
            anim.SetTrigger("HyperJump LR");
            rb.velocity = Vector2.zero;
            StartCoroutine(nameof(DashUpdate));
        }
        private IEnumerator DashUpdate()
        {
            float time = dashingTime;
            while (time > 0)
            {
                rb.AddForce(transform.right.normalized * dashForce, ForceMode2D.Force);
                rb.velocity = new Vector2(rb.velocity.x, 0);
                time -= Time.deltaTime;
                yield return null;
            }
            dashState = DashState.Loading;
            dashFactor = 1;
            rb.velocity = Vector2.zero;
            SetJump(JumpType.None);
            IsFalling = true;
        }
        private void JumpHandler(Action idleJump, Action moveJump)
        {
            if (XInput == 0)
            {
                if (shineSpark.IsCharged && playerController.IsStanUp)
                {
                    idleJump.Invoke();
                    shineSpark.SparkState = ShinesparkState.Prepared;
                }
                else idleJump.Invoke();
            }
            else
                moveJump.Invoke();
        }
        private void Jump()
        {
            bool onMorph = playerController.IsMorphballed;
            bool canStickyToWall = playerController.CanStickToWall;

            if (IsSpinJumping && !SpaceJump && !onMorph && dashEnable && dashState == DashState.Waiting && !HaveWallBehind.canWalljump)
                SetJump(JumpType.Dash);

            if (canStickyToWall)
                CheckForWallsToStick();

            StopCoroutine(nameof(WaitWallJumpSecuence));

            OnJump?.Invoke();

            if (IsSpinJumping && HaveWallBehind.canWalljump && !onMorph)
                StartCoroutine(nameof(WaitWallJumpSecuence));
        }
        private IEnumerator StopWallJump()
        {
            float time = .1f;
            while (time >= 0)
            {
                if (rb.velocity.y < 0)
                    rb.velocity = new(rb.velocity.x, 0);
                yield return null;
                time -= Time.deltaTime;
            }
            SetJump(JumpType.Moving);
        }
        private void CheckForWallsToStick()
        {
            if (Sticky)
            {
                CancelStickyMorph();
                return;
            }

            RaycastHit2D raycastHit2D = Physics2D.CircleCast(
                playerController.TransformCenter, checkRadius, Vector2.zero, 0, groundLayer
            );
            if (raycastHit2D && !Sticky)
            {
                OnLandGround();
                rb.velocity = Vector2.zero;
                rb.constraints |= RigidbodyConstraints2D.FreezePositionY;
                Sticky = true;
                playerController.OnStickyToWall(false);
                onSticky.Invoke(true);
            }
        }
        private void CancelStickyMorph()
        {
            Sticky = false;
            playerController.OnStickyToWall(true);
            rb.constraints &= ~RigidbodyConstraints2D.FreezePositionY;
            rb.velocity = new Vector2(rb.velocity.x, -.01f);
            onSticky.Invoke(false);
        }

        IEnumerator WaitWallJumpSecuence()
        {
            bool behind = false;
            while (IsSpinJumping)
            {
                if (HaveWallBehind.canWalljump && HaveWallBehind.direction.x != XInput && XInput != 0)
                    behind = true;
                if (behind)
                    SetJump(JumpType.WallJump);

                yield return null;
            }
        }


        public void JumpByBomb(Vector3 target)
        {
            if (playerController.IsMorphballed)
            {
                rb.gravityScale = 0;
                linearInerpolation.StartRigidbodyInterpolation(rb.position, target, .5f, rb, true, InterpolationCompleted);
                SetJump(JumpType.Bomb);
            }
        }

        public void StopJump()
        {
            IsJumping = false;
            if (jumpRoutine != null)
                StopCoroutine(jumpRoutine);
            jumpRoutine = null;
        }
        private void OnShinesparkFull()
        {
            IsJumping = false;
            SetJump(JumpType.None);
        }
        public void OnAir()
        {
            if (groundChecker.groundOverHead && !IsFalling)
            {
                StopJump();
                StopAllCoroutines();
            }

            if (JumpType == JumpType.None && !playerController.IsMorphballed)
                IsFalling = true;

            if (IsAirShooting) IsFalling = false;
        }

        public void InterpolationCompleted()
        {
            SetJump(JumpType.None);
            rb.gravityScale = playerController.CurrentGravityForce;
            StopJump();
            StartCoroutine(nameof(RecoverGravityAfterBombJump));
        }
        IEnumerator RecoverGravityAfterBombJump()
        {
            float time = 1;
            float timeElapsed = 0;
            while (timeElapsed <= time)
            {
                yield return new WaitForEndOfFrame();
                float gravity = Mathf.Lerp(0, playerController.CurrentGravityForce, timeElapsed / time);
                rb.gravityScale = gravity;
                timeElapsed += Time.deltaTime;
            }
            rb.gravityScale = playerController.CurrentGravityForce;
        }
    }

    public enum DashState
    {
        Waiting, Dashing, Loading
    }
    public enum JumpType
    {
        Default, Moving, WallJump, Dash, None, Bomb
    }
}
