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
        [SerializeField] float jumpForce = 45, dashForce = 10, dashingTime = .25f;
        [Header("Floor config")]
        [SerializeField] float overHeadCheck = .01f, wallDistance, wallEdgeOffset;
        [SerializeField] CapsuleCollider2D capsule;
        [SerializeField] LayerMask groundLayer;
        [SerializeField] GroundChecker groundChecker;
        [Header("Misc events")]
        public UnityEvent<bool> onScrew;
        [SerializeField] UnityEvent<bool> onSticky;
        [Header("References")]
        [SerializeField] PlayerController playerController;
        [SerializeField] Shinespark shineSpark;
        [SerializeField] ControllerAudio controllerAudio;
        private float jumpTimeCounter, fluidSlow = 1;
        private Rigidbody2D rb;
        private Animator anim;
        public float xInput { get; set; }
        private float spriteCenter;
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
        public float currentJumpForce { get; set; }
        private byte dashFactor = 1;
        private bool groundOverHead
        {
            get
            {
                Vector2 topSide = new Vector2(capsule.bounds.center.x, capsule.bounds.max.y + .005f);
                Vector2 size = new Vector2(capsule.size.x, overHeadCheck);
                // Vector2 topLeft = topSide + new Vector2(-size.x / 2f, 0);
                // Vector2 topRight = topSide + new Vector2(size.x / 2f, 0);
                // Vector2 bottomLeft = topLeft + new Vector2(0, -size.y);
                // Vector2 bottomRight = topRight + new Vector2(0, -size.y);

                // Debug.DrawLine(topLeft, topRight, Color.red);
                // Debug.DrawLine(topRight, bottomRight, Color.red);
                // Debug.DrawLine(bottomRight, bottomLeft, Color.red);
                // Debug.DrawLine(bottomLeft, topLeft, Color.red);
                return Physics2D.BoxCast(topSide, size, 0, Vector2.up, 0, groundLayer);
            }
        }
        private (bool canWalljump, Vector2 direction) wallBehind
        {
            get
            {
                RaycastHit2D wallHit = Physics2D.BoxCast(
                    new Vector2(capsule.bounds.center.x + (capsule.size.x / 2) * -xInput, capsule.bounds.center.y),
                    new Vector2(wallDistance, capsule.bounds.size.y - wallEdgeOffset), 0f, new Vector2(-xInput, 0), wallDistance, groundLayer
                );

                // Debug.DrawRay(new Vector2(capsule.bounds.center.x + (capsule.size.x / 2) * xInput, capsule.bounds.center.y), new Vector2(-xInput, 0) * wallDistance, Color.cyan);

                return (wallHit && Mathf.Round(Vector2.Angle(wallHit.normal, Vector2.up)) == 90, Vector2.right * -xInput);
            }
        }
        public JumpType CurrentJump
        {
            get => jumpType;
            set
            {
                jumpType = value;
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
                }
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
            PlayerEvents.current.onDashCompleteLoad += LoadDash;
            PlayerEvents.current.onResetController += ResetState;
            PlayerEvents.current.onSlow += ApplySlow;
        }
        private void OnDisable()
        {
            PlayerEvents.current.onDashCompleteLoad -= LoadDash;
            PlayerEvents.current.onResetController -= ResetState;
            PlayerEvents.current.onSlow -= ApplySlow;
        }
        private void OnWallJump()
        {
            anim.SetTrigger("WallJump");
            Invoke("StopWallJump", timeInWall);
            rb.velocity = new Vector2(rb.velocity.x, 0);
            onAirShoot = false;
            JumpState();
        }
        private void OnSpin()
        {
            if (!firstAir)
            {
                rb.position = new Vector2(transform.position.x, transform.position.y + capsule.size.y / 2);
                rb.gravityScale = 1;
                firstAir = true;
            }

            JumpState();

            if (playerController.onMorphball)
                controllerAudio.PlayMorphJump();

            if (screwEnable && !playerController.onMorphball)
                onScrew?.Invoke(true);

            onAirShoot = false;
        }
        private void LoadDash()
        {
            dashState = DashState.Waiting;
        }
        private void JumpState()
        {
            groundChecker.OnAir();
            StartCoroutine(nameof(StartJump));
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
        public void ApplySlow(bool applySlow)
        {
            if (applySlow)
                fluidSlow = .90f;
            else
                fluidSlow = 1;
        }
        public void FirstOnGround()
        {
            firstSpaceJump = onAirShoot = isFalling = isJumping = firstAir = false;
            CurrentJump = JumpType.None;
        }
        public void ResetState()
        {
            FirstOnGround();
            CancelStickyMorph();
        }
        public void EnableDash()
        {
            dashEnable = true;
        }
        public void DisableDash()
        {
            dashEnable = false;
        }
        public void OnJumpStart(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                GroundState groundState = playerController.groundState;
                if (groundState != GroundState.Crouched)
                    Jump();

                if (playerController.onMoonWalk)
                {
                    playerController.groundState = GroundState.Stand;
                    playerController.StartedHorizontal();
                }
                groundChecker.canCheckGround = false;
            }
        }
        public void OnJumpCancel(InputAction.CallbackContext context)
        {
            if (context.canceled && playerController.groundState != GroundState.Crouched)
                StartCoroutine(nameof(FixJumpEarlyCancel));
        }
        private IEnumerator FixJumpEarlyCancel()
        {
            yield return new WaitForSeconds(.1f);
            groundChecker.canCheckGround = true;
            StopJump();
        }
        public void AirMovement(float xVelocity, float slow)
        {
            if (isJumping)
                rb.AddForce(Vector2.up * currentJumpForce * (slow + .2f) * Time.deltaTime, ForceMode2D.Force);
            rb.velocity = new Vector2(xVelocity * dashFactor, rb.velocity.y * fluidSlow);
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

                if (groundChecker.isGrounded && !firstSpaceJump)
                {
                    rb.velocity = Vector2.zero;
                    CurrentJump = JumpType.Spin;
                }
                else if (firstSpaceJump)
                {
                    rb.velocity = Vector2.zero;
                    CurrentJump = JumpType.Spin;
                }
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
            CurrentJump = JumpType.None;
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
        public void Jump()
        {
            bool onMorph = playerController.onMorphball;
            bool canStickyToWall = playerController.canStickyToWall;

            if (onSpin && !spaceJump && !onMorph && dashEnable && dashState == DashState.Waiting && !wallBehind.canWalljump)
                CurrentJump = JumpType.Dash;

            if (canStickyToWall)
                CheckForWallsToStick();

            StopCoroutine(nameof(WaitWallJumpSecuence));

            OnJump?.Invoke();

            if (onSpin && wallBehind.canWalljump && !onMorph && groundChecker.canCheckGround)
                StartCoroutine(nameof(WaitWallJumpSecuence));
        }
        void StopWallJump() => CurrentJump = JumpType.Spin;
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
        // private void OnDrawGizmos()
        // {
        //     Gizmos.DrawSphere(playerController.transformCenter, checkRadius);
        // }
        IEnumerator WaitWallJumpSecuence()
        {
            bool behind = false;
            while (onSpin)
            {
                if (wallBehind.canWalljump && wallBehind.direction.x != xInput && xInput != 0)
                    behind = true;
                if (behind)
                    CurrentJump = JumpType.WallJump;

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
            jumpTimeCounter = 0;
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
            AimOnJump();
        }
        public void OnAir(float spriteCenter, bool isMoving, GroundState gr)
        {
            this.spriteCenter = spriteCenter;
            groundChecker.FirstAir();

            if (isMoving && jumpType == JumpType.Default && gr == GroundState.Stand)
                AimOnJump();

            if (groundOverHead)
            {
                rb.velocity = new Vector2(rb.velocity.x, 0);
                StopJump();
                StopCoroutine(nameof(StartJump));
                jumpTimeCounter = 0;
            }

            if (jumpType == JumpType.None && !playerController.onMorphball)
                isFalling = true;
        }

    }

    public enum DashState
    {
        Waiting, Dashing, Loading
    }
    public enum JumpType
    {
        Default, Spin, WallJump, Dash, None
    }
}
