using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Events;
using MetroidDX.Player.Habilities;
using MetroidDX.Player.Audio;
using MetroidDX.Events;
using UnityEngine.InputSystem;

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
        [SerializeField, Range(.01f, 1f)] float bounceTime = 0.35f;
        [SerializeField] float jumpForce = 45, dashForce = 10, dashingTime = .25f;
        [Header("Floor config")]
        [SerializeField] float wallDistance, wallEdgeOffset;
        [SerializeField] CapsuleCollider2D capsule;
        [SerializeField] LayerMask groundLayer;
        [SerializeField] GroundChecker groundChecker;
        [Header("Morphball landing bounce config")]
        [SerializeField] int bouncesAmount = 3;
        [SerializeField, Range(-3, 0)] float ySpeedToBounce;

        [Header("Misc events")]
        public UnityEvent<bool> onScrew;
        [SerializeField] UnityEvent<bool> onSticky;
        [Header("References")]
        [SerializeField] PlayerController playerController;
        [SerializeField] Shinespark shineSpark;
        [SerializeField] ControllerAudio controllerAudio;
        private float jumpTimeCounter, currentBounceCount, currentJumpForce;
        private Rigidbody2D rb;
        private Animator anim;
        public float xInput { get; set; }
        private bool onSpin => jumpType == JumpType.Spin;
        private bool firstAir;
        public bool sticky { get; private set; }
        public bool isFalling { get; set; }
        public bool firstSpaceJump { get; set; }
        private bool screwEnable, spaceEnable, isJumping, onAirShoot, dashEnable;
        private bool spaceJump => onSpin && spaceEnable && !screwEnable;
        public bool screwAttack => onSpin && screwEnable;
        public JumpType jumpType { get; private set; } = JumpType.None;
        private DashState dashState = DashState.Waiting;
        public void SetSpaceJump() => OnJump = OnSpaceJump;
        public void SetNormalJump() => OnJump = OnNormalJump;
        private Action OnJump = delegate { };
        private byte dashFactor = 1;
        private (bool canWalljump, Vector2 direction) wallBehind
        {
            get
            {
                RaycastHit2D wallHit = Physics2D.BoxCast(
                    new Vector2(capsule.bounds.center.x + (capsule.size.x / 2) * -xInput, capsule.bounds.center.y),
                    new Vector2(wallDistance, capsule.bounds.size.y - wallEdgeOffset), 0f, new Vector2(-xInput, 0), wallDistance, groundLayer
                );

                return (wallHit && Mathf.Round(Vector2.Angle(wallHit.normal, Vector2.up)) == 90, Vector2.right * -xInput);
            }
        }
        public void SetJump(JumpType jumpType)
        {
            this.jumpType = jumpType;
            StopCoroutine(nameof(StartJump));
            switch (jumpType)
            {
                case JumpType.Spin:
                    OnSpin();
                    break;
                case JumpType.Default:
                    JumpState();
                    if (playerController.onMorphball)
                        controllerAudio.PlayMorphJump();

                    onAirShoot = false;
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
                case JumpType.Bounce:
                    OnBounceJump();
                    break;
            }
        }
        private void Start()
        {
            OnJump = OnNormalJump;
            currentBounceCount = 0;
            jumpTimeCounter = jumpTime;
            currentJumpForce = jumpForce;
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponentInChildren<Animator>();
        }
        private void OnEnable()
        {
            PlayerEvents.current.onDashCompleteLoad += LoadDash;
            PlayerEvents.current.onResetController += ResetState;
        }
        private void OnDisable()
        {
            PlayerEvents.current.onDashCompleteLoad -= LoadDash;
            PlayerEvents.current.onResetController -= ResetState;
        }
        private void OnWallJump()
        {
            anim.SetTrigger("WallJump");
            Invoke("StopWallJump", timeInWall);
            rb.velocity = rb.velocity / 2;
            onAirShoot = false;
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

            if (playerController.onMorphball)
                controllerAudio.PlayMorphJump();

            if (screwEnable && !playerController.onMorphball)
                onScrew?.Invoke(true);

            onAirShoot = false;
        }
        private void LoadDash() => dashState = DashState.Waiting;
        private void JumpState(string jumpCoroutineName = "StartJump")
        {
            groundChecker.OnAir();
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
                firstSpaceJump = enable;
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
        private void LateUpdate()
        {
            anim.SetBool("Spin", onSpin && !spaceEnable && !screwAttack); /*spin jump*/
            anim.SetBool("AirShoot", onAirShoot); /*air shoot*/
            anim.SetBool("JumpState", jumpType == JumpType.Default);/*jump state*/
            anim.SetBool("SpaceJump", spaceJump);/*space jump*/
            anim.SetBool("Screw", screwAttack);/*screw attack*/
            anim.SetBool("Fall", isFalling);
        }
        public bool FirstOnGround()
        {
            firstSpaceJump = onAirShoot = isFalling = isJumping = firstAir = false;
            if (playerController.onMorphball && rb.velocity.y <= ySpeedToBounce)
            {
                SetJump(JumpType.Bounce);
                return true;
            }
            else
            {
                SetJump(JumpType.None);
                return false;
            }
        }

        public void ResetState()
        {
            FirstOnGround();
            CancelStickyMorph();
        }
        public void EnableDash() => dashEnable = true;
        public void DisableDash() => dashEnable = false;
        public void OnJumpStart(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                GroundState groundState = playerController.groundState;
                if (groundState != GroundState.Crouched)
                    Jump(currentJumpForce);

                if (playerController.onMoonWalk)
                {
                    playerController.groundState = GroundState.Stand;
                    playerController.StartedHorizontal();
                }
            }
        }
        public void OnJumpCancel(InputAction.CallbackContext context)
        {
            if (context.canceled && playerController.groundState != GroundState.Crouched)
                StartCoroutine(nameof(CancelJumpDelay));
        }
        public Vector2 AirMovement(float xVelocity, float slow)
        {
            if (isJumping)
                rb.AddForce(Vector2.up * currentJumpForce * slow * Time.deltaTime, ForceMode2D.Impulse);

            return new Vector2(xVelocity * dashFactor, rb.velocity.y);
        }
        private IEnumerator CancelJumpDelay()
        {
            yield return new WaitForSeconds(.1f);
            groundChecker.canCheckGround = true;
            StopJump();
        }
        private void OnBounceJump()
        {
            if (currentBounceCount < bouncesAmount)
                JumpState(nameof(BounceJump));
            if (currentBounceCount >= bouncesAmount)
            {
                currentBounceCount = 0;
                SetJump(JumpType.None);
            }
        }
        private void OnSpaceJump()
        {
            jumpTimeCounter = jumpTime;

            JumpHandler(OnIdle, OnMoving);

            void OnIdle()
            {
                if (groundChecker.isGrounded)
                    SetJump(JumpType.Default);

            }
            void OnMoving()
            {
                //fix morphball space jump
                if (playerController.onMorphball && !groundChecker.isGrounded)
                    playerController.groundState = GroundState.Stand;

                if (groundChecker.isGrounded && !firstSpaceJump)
                {
                    rb.velocity = Vector2.zero;
                    SetJump(JumpType.Spin);
                }
                else if (firstSpaceJump)
                {
                    rb.velocity = Vector2.zero;
                    SetJump(JumpType.Spin);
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
            void OnMoving() => SetJump(JumpType.Spin);
        }
        private void OnDash()
        {
            dashState = DashState.Dashing;
            isJumping = false;
            dashFactor = 0;
            PlayerEvents.current.DashStart();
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
                rb.AddForce(transform.right.normalized * dashForce * Time.deltaTime, ForceMode2D.Force);
                rb.velocity = new Vector2(rb.velocity.x, 0);
                time -= Time.deltaTime;
                yield return null;
            }
            dashState = DashState.Loading;
            dashFactor = 1;
            rb.velocity = Vector2.zero;
            SetJump(JumpType.None);
            groundChecker.canCheckGround = true;
            isFalling = true;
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
        public void AimOnJump()
        {
            if (!onAirShoot)
            {
                anim.SetTrigger("DoAirShoot");
                onAirShoot = true;
            }
        }
        public void Jump(float jumpForce)
        {
            currentJumpForce = jumpForce;
            bool onMorph = playerController.onMorphball;
            bool canStickyToWall = playerController.canStickyToWall;

            if (onSpin && !spaceJump && !onMorph && dashEnable && dashState == DashState.Waiting && !wallBehind.canWalljump)
                SetJump(JumpType.Dash);

            if (canStickyToWall)
                CheckForWallsToStick();

            StopCoroutine(nameof(WaitWallJumpSecuence));

            OnJump?.Invoke();

            if (onSpin && wallBehind.canWalljump && !onMorph && groundChecker.canCheckGround)
                StartCoroutine(nameof(WaitWallJumpSecuence));
        }
        void StopWallJump() => SetJump(JumpType.Spin);
        private void CheckForWallsToStick()
        {
            if (sticky)
            {
                CancelStickyMorph();
                return;
            }

            RaycastHit2D raycastHit2D = Physics2D.CircleCast(
                playerController.transformCenter, checkRadius, Vector2.zero, 0, groundLayer
            );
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
        private void CancelStickyMorph()
        {
            sticky = false;
            playerController.OnStickyToWall(true);
            rb.constraints &= ~RigidbodyConstraints2D.FreezePositionY;
            rb.velocity = new Vector2(rb.velocity.x, -.01f);
            onSticky.Invoke(false);
        }

        IEnumerator WaitWallJumpSecuence()
        {
            bool behind = false;
            while (onSpin)
            {
                if (wallBehind.canWalljump && wallBehind.direction.x != xInput && xInput != 0)
                    behind = true;
                if (behind)
                    SetJump(JumpType.WallJump);

                yield return null;
            }
        }

        IEnumerator StartJump()
        {
            jumpTimeCounter = jumpTime;
            currentBounceCount++;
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
        IEnumerator BounceJump()
        {
            jumpTimeCounter = bounceTime / (currentBounceCount + 1);
            while (jumpTimeCounter > 0)
            {
                jumpTimeCounter -= Time.deltaTime;
                yield return null;
            }
            currentBounceCount++;
            SetJump(JumpType.None);
            groundChecker.canCheckGround = true;
            StopJump();
        }
        public void JumpByBomb()
        {
            if (playerController.onMorphball)
                SetJump(JumpType.Bomb);
        }

        public void StopJump() { isJumping = false; jumpTimeCounter = 0; }
        private void OnShinesparkFull()
        {
            isJumping = false;
            SetJump(JumpType.None);
        }
        public void TryShootOnAir()
        {
            AimOnJump();
        }
        public void OnAir(bool isMoving, GroundState gr)
        {
            groundChecker.FirstAir();

            if (isMoving && jumpType == JumpType.Default && gr == GroundState.Stand)
                AimOnJump();

            ///TODO: check if it is necessary

            // if (groundOverHead)
            // {
            //     rb.velocity = new Vector2(rb.velocity.x, 0);
            //     StopJump();
            //     StopCoroutine(nameof(StartJump));
            //     jumpTimeCounter = 0;
            // }

            if (jumpType == JumpType.None && !playerController.onMorphball)
                isFalling = groundChecker.canCheckGround = true;
        }

    }

    public enum DashState
    {
        Waiting, Dashing, Loading
    }
    public enum JumpType
    {
        Default, Spin, WallJump, Dash, None, Bomb, Bounce
    }
}
