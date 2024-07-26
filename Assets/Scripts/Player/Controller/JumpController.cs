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
        [Header("Sticky bomb settings")]
        [SerializeField] float checkRadius;
        [Header("Jump settings")]
        [Tooltip("Time on wall when player is wall jumping")]
        [SerializeField, Range(.01f, 1f)] float jumpForce = .64f;
        [SerializeField, Range(.01f, 1f)] float jumpTime = .25f;
        [Header("Floor config")]
        [SerializeField] float wallDistance, wallEdgeOffset;
        [SerializeField] CapsuleCollider2D capsule;
        [SerializeField] LayerMask groundLayer;
        [SerializeField] GroundChecker groundChecker;
        [Header("Misc events")]
        public UnityEvent<bool> onScrew;
        [SerializeField] UnityEvent<bool> onSticky;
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
        public bool Sticky { get; private set; }
        public bool IsFalling { get; set; }
        public bool FirstSpaceJump { get; set; }
        public bool IsScrewLocked { get; set; }
        public bool IsSpaceLocked { get; set; }
        public bool IsDashLocked { get; set; }
        public bool IsJumping { get; set; }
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
        public int EnemiesOver { get; set; }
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
            currentJumpTime = jumpTime;
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponentInChildren<Animator>();
            linearInerpolation = GetComponent<LinearInterpolation>();
            InitGhost();
        }
        private void OnDestroy()
        {
            Destroy(ghost.gameObject);
        }
        private void OnWallJump()
        {
            rb.velocity = Vector2.zero;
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
            anim.SetBool(walljump, JumpType == JumpType.WallJump);
            anim.SetBool(spin, IsSpinJumping && !spaceEnable && !onMorphball);
            anim.SetBool(idleJump, JumpType == JumpType.Default);
            anim.SetBool(space, IsSpinJumping && spaceEnable && !screwEnable && !onMorphball);
            anim.SetBool(screw, IsSpinJumping && screwEnable && !IsScrewLocked && !IsAirShooting && !isAiming && !onMorphball);
            anim.SetBool(fall, IsFalling);
        }
        public void LandOnGround()
        {
            powerState.GetOutScrewAttack();
            StopJump();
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
                StartCoroutine(nameof(CancelJumpDelay));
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
                if (screwEnable)
                    onScrew?.Invoke(true);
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
            bool canStickyToWall = playerController.CanStickToWall;

            if (IsSpinJumping && !onMorph && !IsDashLocked && dashEnable && !HasWallBehind.canWalljump)
                SetJump(JumpType.Dash);

            if (canStickyToWall)
                CheckForWallsToStick();

            StopCoroutine(nameof(WaitWallJumpSecuence));

            OnJump?.Invoke();

            if (IsSpinJumping && HasWallBehind.canWalljump && !onMorph)
                StartCoroutine(nameof(WaitWallJumpSecuence));
        }
        private void StartSpinjumpAfterWalljump()
        {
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
                LandOnGround();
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
            rb.velocity = velocity;
        }

        public void ApplySlow(SlowData newSlow)
        {
            if (jumpForceFactor >= newSlow.JumpForceSlow)
                jumpForceFactor = newSlow.JumpForceSlow;

            switch (newSlow.slowType)
            {
                case SlowType.Enemy:
                    EnemiesOver++;
                    break;
                case SlowType.Laser:
                    StopJump();
                    break;
            }
        }

        public void RevokeSlow(SlowData slow)
        {
            if (slow.slowType == SlowType.Enemy)
                EnemiesOver--;

            if (EnemiesOver == 0)
            {
                jumpForceFactor = 1;
            }
        }
    }
    public enum JumpType
    {
        Default, Moving, WallJump, Dash, None, Bomb
    }
}
