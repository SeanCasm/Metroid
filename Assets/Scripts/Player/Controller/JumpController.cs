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
    [RequireComponent(typeof(SpaceJump))]
    [RequireComponent(typeof(Dash))]
    public class JumpController : MonoBehaviour, Ix, ISlowable
    {
        [Header("Jump settings")]
        [Tooltip("Time on wall when player is wall jumping")]
        [SerializeField, Range(.01f, 1f)] float jumpForce = .64f;
        [SerializeField, Range(.01f, 1f)] float jumpTime = .25f;
        [Header("Floor config")]
        [SerializeField] float wallDistance, wallEdgeOffset;
        [SerializeField] CapsuleCollider2D capsule;
        [SerializeField] LayerMask groundLayer;
        [SerializeField] GroundChecker groundChecker;
        [Header("References")]
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] GameObject ghostPrefab;
        [SerializeField] PlayerController playerController;
        [SerializeField] Shinespark shineSpark;
        [SerializeField] ControllerAudio controllerAudio;
        [SerializeField] SpaceJump spaceJump;
        [SerializeField] Dash dash;
        [SerializeField] PlayerPowerState powerState;
        Ghost ghost;
        private LinearInterpolation linearInerpolation;
        private float currentJumpTime;
        private Rigidbody2D rb;
        private Animator anim;
        private bool firstAir;
        private bool IsSpinJumping => JumpType == JumpType.Moving;
        private bool IsDashing => JumpType == JumpType.Dash;
        public bool IsAirShooting { get; set; }
        public bool IsFalling { get; set; }
        public bool FirstSpaceJump { get; set; }
        public bool IsScrewLocked { get; set; }
        public bool IsSpaceLocked { get; set; }
        public bool IsDashLocked { get; set; }
        public bool IsJumping { get; set; }
        public float FallingSpeedLimiter { get; set; } = 1;

        private bool screwEnable, spaceEnable, dashEnable;
        public JumpType JumpType { get; private set; } = JumpType.None;
        public void SetSpaceJump() => OnJump = OnSpaceJump;
        public void SetNormalJump() => OnJump = OnNormalJump;
        private Action OnJump = delegate { };
        private readonly int spin = Animator.StringToHash("Spin");
        private readonly int walljump = Animator.StringToHash("Walljump");
        private readonly int idleJump = Animator.StringToHash("IdleJump");
        private readonly int fall = Animator.StringToHash("Fall");
        private readonly int space = Animator.StringToHash("SpaceJump");
        private readonly int screw = Animator.StringToHash("Screw");
        private float jumpForceFactor = 1;
        private (bool canWalljump, Vector2 direction) HasWallBehind
        {
            get
            {
                Vector2 boxCastOrigin = new(
                        capsule.bounds.center.x + capsule.bounds.extents.x * -transform.right.x
                        , capsule.bounds.center.y
                );

                RaycastHit2D wallHit = Physics2D.BoxCast(
                    boxCastOrigin,
                    new Vector2(wallDistance, capsule.bounds.size.y - wallEdgeOffset),
                    0f,
                    -transform.right,
                    wallDistance,
                    groundLayer
                );

                return (wallHit && Mathf.Round(Vector2.Angle(wallHit.normal, Vector2.up)) == 90, Vector2.right * -transform.right.x);
            }
        }


        public void SetJump(JumpType jumpType)
        {
            this.JumpType = jumpType;
            StopJump();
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
            currentJumpTime = jumpTime;
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponentInChildren<Animator>();
            linearInerpolation = GetComponent<LinearInterpolation>();
            InitGhost();
        }
        private void OnDestroy()
        {
            if (ghost)
                Destroy(ghost.gameObject);
        }
        private void OnWallJump()
        {
            Invoke(nameof(StartSpinjumpAfterWalljump), .1f);
            JumpState();
        }
        private void OnSpin()
        {
            JumpState();

            if (playerController.IsMorphballed)
                controllerAudio.PlayMorphJump();
        }

        private void JumpState()
        {
            if (!firstAir)
            {
                rb.position = new Vector2(transform.position.x, transform.position.y + .08f);
                firstAir = true;
            }
            groundChecker.FirstAir();
            IsJumping = true;
        }
        public void SetSpaceFromAnimatorState(bool enable)
        {
            if (spaceEnable)
                FirstSpaceJump = enable;
        }
        #region UnityEvents from PlayerInventory
        public void UpdateSpaceSelection(bool isSelected)
        {
            spaceEnable = isSelected;
            if (isSelected)
                SetSpaceJump();
            else
                SetNormalJump();
        }
        public void UpdateScrewSelection(bool isSelected)
        {
            screwEnable = isSelected;
        }
        public void UpdateBootsSelection(bool selected)
        {
            currentJumpTime = selected ? jumpTime + .18f : jumpTime;
        }

        public void UpdateDashSelection(bool isSelected)
        {
            dashEnable = isSelected;
        }
        #endregion
        public void AnimStates(Animator anim, bool isAiming, bool onMorphball)
        {
            bool spaceJumpAvailable = spaceEnable && !IsSpaceLocked;
            bool screwAvailable = screwEnable && !IsScrewLocked;
            anim.SetBool(walljump, JumpType == JumpType.WallJump);
            anim.SetBool(spin, IsSpinJumping && !spaceEnable && !screwAvailable && !onMorphball);
            anim.SetBool(idleJump, JumpType == JumpType.Default);
            anim.SetBool(space, IsSpinJumping && spaceJumpAvailable && !screwAvailable && !onMorphball);
            anim.SetBool(screw, IsSpinJumping && screwAvailable && !IsAirShooting && !isAiming && !onMorphball);
            anim.SetBool(fall, IsFalling);
        }
        public void OnPlayerHurt()
        {
            powerState.GetOutScrewAttack();
            StopJump();
            SetGround();
        }
        public void LandOnGround()
        {
            powerState.GetOutScrewAttack();
            StopJump();
            SetGround();
            controllerAudio.PlayLand();
        }
        public void SetGround()
        {
            IsAirShooting = FirstSpaceJump = IsFalling = IsJumping = firstAir = false;
            SetJump(JumpType.None);
        }
        public void OnJumpStart(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                playerController.CancelMoonWalkingOnJump();

                if (playerController.IsStanUp || playerController.IsMorphballed)
                    Jump();
            }
        }
        public void OnJumpCancel(InputAction.CallbackContext context)
        {
            if (context.canceled && !playerController.IsCrouched)
            {
                StartCoroutine(nameof(CancelJumpDelay));
            }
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
            void OnIdle()
            {
                if (groundChecker.IsGrounded)
                    SetJump(JumpType.Default);

            }
            void OnMoving()
            {

                //fixs morphball space jump
                if (playerController.IsMorphballed && !groundChecker.IsGrounded)
                {
                    playerController.GroundState = GroundState.Stand;
                    rb.velocity = Vector2.right * rb.velocity.x;
                }

                if (groundChecker.IsGrounded && !FirstSpaceJump)
                {
                    rb.velocity = Vector2.zero;
                    SetJump(JumpType.Moving);
                }
                else if (FirstSpaceJump)
                {
                    rb.velocity = Vector2.zero;
                    SetJump(JumpType.Moving);
                    spaceJump.StartCooldown();
                }

                if (screwEnable && !IsScrewLocked)
                    powerState.EnableScrew();
            }
        }
        private void OnNormalJump()
        {
            if (groundChecker.IsGrounded)
            {
                JumpHandler(OnIdle, OnMoving);
            }

            void OnIdle() => SetJump(JumpType.Default);
            void OnMoving()
            {
                SetJump(JumpType.Moving);
                if (screwEnable && !IsScrewLocked)
                    powerState.EnableScrew();
            }
        }
        private void OnDash()
        {
            IsJumping = false;
            anim.SetTrigger("HyperJump LR");
            Invoke(nameof(DashCompleted), jumpTime / 2);
            dash.StartCooldown(jumpTime / 2);
        }
        public void DashCompleted()
        {
            SetJump(JumpType.None);
            IsFalling = true;
        }
        private void JumpHandler(Action idleJump, Action moveJump)
        {
            if (!playerController.IsMoving)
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

            if (IsSpinJumping && !onMorph && !IsDashLocked && dashEnable && !HasWallBehind.canWalljump)
                SetJump(JumpType.Dash);

            StopCoroutine(nameof(WaitWallJumpSecuence));

            OnJump?.Invoke();

            if (IsSpinJumping && HasWallBehind.canWalljump && !onMorph)
                StartCoroutine(nameof(WaitWallJumpSecuence));
        }
        private void StartSpinjumpAfterWalljump()
        {
            SetJump(JumpType.Moving);
        }
        IEnumerator WaitWallJumpSecuence()
        {
            while (IsSpinJumping)
            {
                if (HasWallBehind.canWalljump && HasWallBehind.direction.x != transform.right.x && playerController.IsMoving)
                    SetJump(JumpType.WallJump);

                yield return null;
            }
        }

        public void MorphWhileJumping()
        {
            if (IsJumping)
            {
                JumpType = JumpType.Moving;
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
            elapsedTime = 0;
        }
        private void OnShinesparkFull()
        {
            IsJumping = false;
            SetJump(JumpType.None);
        }
        public void DisableGhost()
        {
            ghost.Disable();
        }
        public void OnAir(bool hasGroundOverHead, bool isGrounded)
        {
            if (isGrounded)
            {
                DisableGhost();
                return;
            }
            if (JumpType == JumpType.WallJump)
                rb.velocity = Vector2.zero;
            else
            if (hasGroundOverHead && !IsFalling)
            {
                StopJump();
                StopAllCoroutines();
            }
            if (IsSpinJumping || IsDashing)
                UpdateGhost();
            else
                ghost.Disable();

            if (JumpType == JumpType.None && !playerController.IsMorphballed)
                IsFalling = true;

            if (IsAirShooting) IsFalling = false;
        }
        void InitGhost()
        {
            ghost = Instantiate(ghostPrefab, transform.position, Quaternion.identity, null).GetComponent<Ghost>();
            ghost.Init(8);
        }
        void UpdateGhost()
        {
            if (!ghost.gameObject.activeSelf)
                ghost.UpdatePositionImmediately(spriteRenderer.sprite, false, transform);
            else
                ghost.UpdatePosition(spriteRenderer.sprite, false, transform);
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
        float elapsedTime = 0;
        public void UpdateVelocity(float xVelocity)
        {
            Vector2 velocity = new(xVelocity, rb.velocity.y);
            if (JumpType == JumpType.Dash)
            {
                velocity = new(12 * (jumpForce * jumpForceFactor) * transform.right.x, 0);
            }
            else
            if (elapsedTime < currentJumpTime && IsJumping)
            {
                rb.AddForce(Vector2.up * (jumpForce * jumpForceFactor), ForceMode2D.Impulse);
                velocity.y = rb.velocity.y;
                elapsedTime += Time.fixedDeltaTime;
            }
            else
            {
                StopJump();
            }
            if (velocity.y <= -2f && FallingSpeedLimiter < 0)
                velocity.y = FallingSpeedLimiter;
            rb.velocity = velocity;
        }

        public void ApplySlow(SlowData newSlow)
        {
            switch (newSlow.slowType)
            {
                case SlowType.Enemy:
                    jumpForceFactor -= .3f;
                    break;
                case SlowType.Liquid:
                    FallingSpeedLimiter = -1f;
                    jumpForceFactor -= .15f;
                    break;
                case SlowType.Laser:
                    jumpForceFactor -= .5f;
                    FallingSpeedLimiter = 0;
                    StopJump();
                    break;
            }
            if (jumpForceFactor <= .3f)
                jumpForceFactor = .3f;

        }

        public void RevokeSlow(SlowData slow)
        {
            switch (slow.slowType)
            {
                case SlowType.Enemy:
                    jumpForceFactor += .3f;
                    break;
                case SlowType.Liquid:
                    FallingSpeedLimiter = 1;
                    jumpForceFactor += 3f;
                    break;
                case SlowType.Laser:
                    jumpForceFactor += 5f;
                    FallingSpeedLimiter = 1;
                    StopJump();
                    break;
            }
            if (jumpForceFactor > 1)
                jumpForceFactor = 1;
        }
    }
    public enum JumpType
    {
        Default, Moving, WallJump, Dash, None, Bomb
    }
}
