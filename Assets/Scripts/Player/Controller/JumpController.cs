using System.Collections;
using UnityEngine;
using System;
using UnityEngine.Events;
using MetroidDX.Player.Audio;
using MetroidDX.Events;
using UnityEngine.InputSystem;
using MetroidDX.Player.Habilities;

namespace MetroidDX.Player
{
    public class JumpController : MonoBehaviour
    {
        [Header("Sticky bomb settings")]
        [SerializeField] float checkRadius;
        [Header("Jump settings")]
        [Tooltip("Time on wall when player is wall jumping")]
        [SerializeField, Range(.01f, 1f)] float jumpTime = 0.35f;
        [SerializeField] float jumpForce = 45, dashForce = 10, dashingTime = .25f;
        [Header("Floor config")]
        [SerializeField] float wallDistance, wallEdgeOffset;
        [SerializeField] CapsuleCollider2D capsule;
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
        private float jumpTimeCounter, currentJumpForce;
        private Rigidbody2D rb;
        private Animator anim;
        public float XInput { get; set; }
        private bool IsSpinJumping => JumpType == JumpType.Moving;
        private bool firstAir;
        public bool InAirShooting { get; set; }
        public bool Sticky { get; private set; }
        public bool IsFalling { get; set; }
        public bool FirstSpaceJump { get; set; }
        public bool IsScrewLocked { get; set; }
        public bool IsSpaceLocked { get; set; }
        public bool CanJump { get; set; } = true;
        private bool screwEnable, spaceEnable, isJumping, dashEnable;
        private bool SpaceJump => IsSpinJumping && spaceEnable && !screwEnable && !IsSpaceLocked;
        private bool ScrewAttack => IsSpinJumping && screwEnable && !IsScrewLocked;
        public JumpType JumpType { get; private set; } = JumpType.None;
        private DashState dashState = DashState.Waiting;
        public void SetSpaceJump() => OnJump = OnSpaceJump;
        public void SetNormalJump() => OnJump = OnNormalJump;
        private Action OnJump = delegate { };
        private byte dashFactor = 1;
        private int spin = Animator.StringToHash("Spin");
        private int idleJump = Animator.StringToHash("IdleJump");
        private int fall = Animator.StringToHash("Fall");
        private int space = Animator.StringToHash("SpaceJump");
        private int screw = Animator.StringToHash("Screw");
        private const int spaceJumpMaxCount = 3;

        private (bool canWalljump, Vector2 direction) HaveWallBehind
        {
            get
            {
                RaycastHit2D wallHit = Physics2D.BoxCast(
                    new Vector2(capsule.bounds.center.x + (capsule.size.x / 2) * -XInput, capsule.bounds.center.y),
                    new Vector2(wallDistance, capsule.bounds.size.y - wallEdgeOffset), 0f, new Vector2(-XInput, 0), wallDistance, groundLayer
                );

                return (wallHit && Mathf.Round(Vector2.Angle(wallHit.normal, Vector2.up)) == 90, Vector2.right * -XInput);
            }
        }
        public void SetJump(JumpType jumpType)
        {
            this.JumpType = jumpType;
            StopCoroutine(nameof(StartJump));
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
                    jumpTimeCounter = jumpTime;
                    onScrew?.Invoke(false);
                    break;
                case JumpType.WallJump:
                    OnWallJump();
                    break;
                case JumpType.Dash:
                    OnDash();
                    break;
                case JumpType.Bomb:
                    OnBombJump();
                    break;
            }
        }
        private void Start()
        {
            OnJump = OnNormalJump;
            jumpTimeCounter = jumpTime;
            currentJumpForce = jumpForce;
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponentInChildren<Animator>();
        }
        private void OnEnable()
        {
            PlayerEvents.current.OnResetController += ResetState;
        }
        private void OnDisable()
        {
            PlayerEvents.current.OnResetController -= ResetState;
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
            if (!firstAir)
            {
                rb.position = new Vector2(transform.position.x, transform.position.y + capsule.size.y / 2);
                firstAir = true;
            }

            JumpState();

            if (playerController.IsMorphballed)
                controllerAudio.PlayMorphJump();
        }

        public void LoadDash() => dashState = DashState.Waiting;
        private void JumpState(string jumpCoroutineName = "StartJump")
        {
            groundChecker.FirstAir();
            StartCoroutine(jumpCoroutineName);
            isJumping = true;
        }
        public void ChangeJumpForce(bool selected)
        {
            currentJumpForce = selected ? jumpForce * 1.15f : jumpForce;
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
            anim.SetBool(screw, ScrewAttack && !InAirShooting && !isAiming && !onMorphball);
            anim.SetBool(fall, IsFalling);
        }
        public void LandOnGround()
        {
            SetGround();
            controllerAudio.PlayLand();
        }
        private void SetGround()
        {
            InAirShooting = FirstSpaceJump = IsFalling = isJumping = firstAir = false;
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
                if (playerController.IsStanded || playerController.IsMorphballed)
                    Jump(currentJumpForce);

                if (playerController.IsMoonwalking)
                {
                    playerController.GroundState = GroundState.Stand;
                    playerController.StartedHorizontal();
                }
            }
        }
        public void OnJumpCancel(InputAction.CallbackContext context)
        {
            if (!CanJump)
                return;

            if (context.canceled && playerController.GroundState != GroundState.Crouched)
                StartCoroutine(nameof(CancelJumpDelay));
        }
        public Vector2 AirMovement(float xVelocity, float jumpSlow)
        {
            if (isJumping)
                rb.AddForce(Vector2.up * currentJumpForce * jumpSlow, ForceMode2D.Impulse);

            return new Vector2(xVelocity * dashFactor, rb.velocity.y);
        }
        private IEnumerator CancelJumpDelay()
        {
            yield return new WaitForSeconds(.1f);
            groundChecker.canCheckGround = true;
            StopJump();
        }
        private void OnSpaceJump()
        {
            if (IsSpaceLocked)
                return;
            jumpTimeCounter = jumpTime;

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
        private void OnBombJump()
        {
            JumpState(nameof(BombJump));
        }
        private void OnNormalJump()
        {
            if (groundChecker.isGrounded)
            {
                jumpTimeCounter = jumpTime;
                JumpHandler(OnIdle, OnMoving);
            }

            void OnIdle() => SetJump(JumpType.Default);
            void OnMoving() => SetJump(JumpType.Moving);
        }
        private void OnDash()
        {
            dashState = DashState.Dashing;
            isJumping = false;
            dashFactor = 0;
            onDashStart?.Invoke();
            anim.SetTrigger("HyperJump LR");
            groundChecker.canCheckGround = false;
            rb.velocity = Vector2.zero;
            StartCoroutine(nameof(Dashing));
        }
        private IEnumerator Dashing()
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
            groundChecker.canCheckGround = true;
            IsFalling = true;
        }
        private void JumpHandler(Action idleJump, Action moveJump)
        {
            if (XInput == 0)
            {
                if (shineSpark.SparkState == SparkSate.Charged
                    && playerController.GroundState == GroundState.Stand)
                {
                    idleJump.Invoke();
                    shineSpark.SparkState = SparkSate.Prepared;
                }
                else idleJump.Invoke();
            }
            else
                moveJump.Invoke();
        }
        public void Jump(float jumpForce)
        {
            currentJumpForce = jumpForce;
            bool onMorph = playerController.IsMorphballed;
            bool canStickyToWall = playerController.CanStickToWall;

            if (IsSpinJumping && !SpaceJump && !onMorph && dashEnable && dashState == DashState.Waiting && !HaveWallBehind.canWalljump)
                SetJump(JumpType.Dash);

            if (canStickyToWall)
                CheckForWallsToStick();

            StopCoroutine(nameof(WaitWallJumpSecuence));

            OnJump?.Invoke();

            if (IsSpinJumping && HaveWallBehind.canWalljump && !onMorph && groundChecker.canCheckGround)
                StartCoroutine(nameof(WaitWallJumpSecuence));
        }
        private IEnumerator StopWallJump()
        {
            yield return new WaitForSeconds(.1f);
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

        IEnumerator StartJump()
        {
            jumpTimeCounter = jumpTime;
            while (jumpTimeCounter > 0)
            {
                jumpTimeCounter -= Time.deltaTime;
                yield return null;
            }
            groundChecker.canCheckGround = true;
            StopJump();
        }
        IEnumerator BombJump()
        {
            jumpTimeCounter = jumpTime / 1.2f;
            while (jumpTimeCounter > 0)
            {
                rb.velocity = new Vector2(rb.velocity.x, Mathf.Clamp(rb.velocity.y, .1f, 2));
                jumpTimeCounter -= Time.deltaTime;
                yield return null;
            }
            SetJump(JumpType.None);
            groundChecker.canCheckGround = true;
            StopJump();
        }
        public void JumpByBomb()
        {
            if (playerController.IsMorphballed)
                SetJump(JumpType.Bomb);
        }

        public void StopJump() { isJumping = false; jumpTimeCounter = 0; }
        private void OnShinesparkFull()
        {
            isJumping = false;
            SetJump(JumpType.None);
        }
        public void OnAir()
        {
            if (groundChecker.groundOverHead && !IsFalling)
            {
                StopJump();
                StopAllCoroutines();
                groundChecker.canCheckGround = true;
            }

            if (JumpType == JumpType.None && !playerController.IsMorphballed)
                IsFalling = groundChecker.canCheckGround = true;

            if (InAirShooting) IsFalling = false;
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
