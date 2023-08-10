using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using MetroidDX.GameInput;
using MetroidDX.Events;
using UnityEngine.InputSystem.Interactions;
using MetroidDX.Game.UI;
using System.Collections.Generic;

namespace MetroidDX.Player
{
    public class PlayerController : MonoBehaviour, ISlowable
    {
        #region Properties
        [Header("Floor config")]
        [SerializeField] GroundChecker groundChecker;
        [Tooltip("The amount of time to reach the running speed")]
        [SerializeField] float maxDelay = 1.25f;
        [Header("Running and Speed Booster config")]
        [SerializeField, Range(0, 200)] float speed = 88f;
        [Tooltip("Standard running without any boost.")]
        [SerializeField, Range(0, 250)] float runningSpeed = 100;
        [Tooltip("Speed Booster max speed")]
        [SerializeField, Range(100, 350)] float speedBooster = 140;
        [SerializeField, Range(100, 350)] float maxSpeed;
        [SerializeField, Range(0.14f, 10)] float speedIncreaseOverTime = 1.5f;
        [Header("References")]
        [SerializeField] JumpController jumpController;
        [SerializeField] SkinSwapper skinSwapper;
        [SerializeField] Shinespark shinespark;
        [SerializeField] HandCannon handCannon;
        [SerializeField] CapsuleCollider2D capsule;
        [SerializeField] BoxCollider2D edge, headCollider;
        [SerializeField] SpriteRenderer spriteRenderer;
        private float currentSpeed;
        public bool onSpeedBooster => currentSpeed == speedBooster;
        public RunningState runningState { get; set; } = RunningState.Default;
        public bool isRunning => runningState == RunningState.Running;
        public bool isAiming => aim.isAiming;
        private float yInput = 0, spriteCenter, xInput = 0;
        private float slow = 1, xVelocity = 0;
        private bool isGrounded = true;
        private PlayerPowerState powerState;
        private Animator anim;
        public GroundState groundState { get; set; } = GroundState.Stand;
        public Status status { get; set; } = Status.Normal;
        public bool isMoving => xInput != 0;
        private bool isCrouched => groundState == GroundState.Crouched;
        public bool onMorphball => groundState == GroundState.Morphball;
        public bool onStand => groundState == GroundState.Stand;
        public bool isLandingOnGround => groundState == GroundState.Land;
        public bool onMoonWalk => groundState == GroundState.MoonWalk && isMoving;
        public bool canStickyToWall => onMorphball && canStick && !isGrounded;
        private bool groundOverHead;
        public bool canStick { get; set; } = false;
        public bool leftLook { get; set; }
        public Rigidbody2D rb { get; private set; }
        private Aim aim;
        private int morph = Animator.StringToHash("Morph");
        private int run = Animator.StringToHash("Run");
        private int crouch = Animator.StringToHash("Crouch");
        private int idle = Animator.StringToHash("Idle");
        private int grounded = Animator.StringToHash("IsGrounded");
        private int save = Animator.StringToHash("Save");
        private int moonWalk = Animator.StringToHash("MoonWalk");
        private int stand = Animator.StringToHash("Stand");
        private int angleAim = Animator.StringToHash("AngleAim");
        private int animSpeed = Animator.StringToHash("AnimSpeed");
        private int upDown = Animator.StringToHash("UpDown");
        private int velY = Animator.StringToHash("VelY");
        public Vector3 transformCenter => jumpController.jumpType == JumpType.Moving
                ? transform.position
                : new Vector3(transform.position.x, transform.position.y + spriteCenter);
        #endregion
        #region Unity methods
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponentInChildren<Animator>();
            powerState = GetComponent<PlayerPowerState>();
            currentSpeed = speed;
            maxSpeed = speed;
            aim = new Aim(CheckAimUp);
        }
        private void OnEnable()
        {
            PlayerEvents.current.onResetController += ResetState;
            PlayerEvents.current.onDownflash += CheckDownKey;
            PlayerEvents.current.onResetController += StopRun;
        }
        private void OnDisable()
        {
            PlayerEvents.current.onResetController -= ResetState;
            PlayerEvents.current.onDownflash -= CheckDownKey;
            PlayerEvents.current.onResetController -= StopRun;
        }
        void Update()
        {
            if (Time.timeScale > 0)
                FrameActions();
        }

        void FixedUpdate()
        {
            if (status != Status.Hurt && Time.timeScale > 0)
                CalculatePhysics();
        }
        void LateUpdate()
        {
            if (Time.timeScale > 0)
            {
                AnimStates();
                CapsulePosition();
            }
        }

        #endregion
        private bool CheckDownKey() => yInput < 0;
        public void RecoverSpeed() => slow = 1;
        public void CapsulePosition()
        {
            float y = spriteRenderer.bounds.size.y;
            spriteCenter = y / 2;
            capsule.size = new Vector2(.075f, y - 0.026f);
            if (jumpController.jumpType == JumpType.Moving && !onMorphball && !isAiming)
            {
                capsule.size = new Vector2(.075f, .25f);
                capsule.transform.localPosition = Vector3.zero;
            }
            else
            {
                capsule.transform.localPosition = new Vector3(0, spriteCenter + .026f);
            }
            headCollider.transform.position = new Vector3(
                capsule.bounds.center.x,
                capsule.bounds.max.y - headCollider.size.y / 2
            );
            edge.transform.position = new Vector3(
                capsule.bounds.center.x,
                capsule.bounds.min.y + edge.size.y
            );
        }
        private void FrameActions()
        {
            groundOverHead = groundChecker.groundOverHead;
            xVelocity = onMoonWalk
                ? MoonWalkVelocity(xInput, slow)
                : RunningVelocity(xInput, slow);

            if (status == Status.Hurt || groundState == GroundState.Event)
                return;

            groundChecker.CheckGround(xInput, slow, FirstOnGround);
            isGrounded = groundChecker.isGrounded;

            if (groundState == GroundState.MoonWalk)
            {
                if (leftLook && xInput < 0) OnLeft(false);
                else if (!leftLook && xInput > 0) OnLeft(true);
            }

            if (shinespark.SparkState != SparkSate.Spark)
            {
                if (isGrounded) OnGround();
                else jumpController.OnAir(isMoving, groundState);

                jumpController.xInput = xInput;
            }

        }
        private void CalculatePhysics()
        {
            if (isGrounded && !isLandingOnGround)
                rb.velocity = groundChecker.OnGroundMovement(xVelocity);
            else
            if (!isGrounded && !isLandingOnGround)
                rb.velocity = jumpController.AirMovement(xVelocity * .80f, slow);
        }
        public void OnSave(Vector2 position, float time)
        {
            ResetState();
            groundState = GroundState.Event;
            jumpController.ResetState();
            PlayerControllerInput.instance.Disable();
            SetTransformCenter(position);
            rb.velocity = Vector2.zero;
            Invoke("StopAnimation", time);
        }
        /// <summary>
        /// Called in animation event when saving or picking up gravity jump item.
        /// </summary>
        public void StopAnimation()
        {
            groundState = GroundState.Stand;
            Pause.current.Enable();
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
        }

        #region On ground methods
        void OnGround()
        {
            Run(xInput, slow);
        }
        internal void FirstOnGround()
        {
            aim.StopAimDown();
            aim.StopAimUp();
            xInput = xInput * 0.85f;
            if (xInput != 0)
                StartCoroutine(nameof(IncreaseSpeed));

            if (jumpController.jumpType == JumpType.Default)
                return;

            if (jumpController.jumpType == JumpType.None || !groundOverHead)
                return;


            handCannon.OnStand?.Invoke();
        }
        #endregion
        private void AnimStates()
        {
            bool isRunning = isGrounded && isMoving && !groundChecker.wallInFront && !isLandingOnGround;
            bool isIdle = isGrounded && (!isMoving || groundChecker.wallInFront) && !isLandingOnGround;

            anim.SetBool(morph, onMorphball);
            anim.SetBool(run, isRunning && groundState == GroundState.Stand);
            anim.SetBool(crouch, isCrouched);
            anim.SetBool(idle, isIdle); //idle
            anim.SetBool(grounded, isGrounded);
            anim.SetBool(save, groundState == GroundState.Event);
            anim.SetBool(moonWalk, onMoonWalk);
            anim.SetBool(stand, onStand && isIdle);

            (int id, bool condition) = handCannon.AnimStates();
            anim.SetBool(id, condition || jumpController.onAirShoot);

            anim.SetFloat(animSpeed, slow);
            anim.SetFloat(velY, rb.velocity.y);

            jumpController.AnimStates(anim);
            aim.AnimStates(anim, angleAim, upDown);
        }
        #region Public methods

        private void OnShinesparkFull()
        {
            rb.gravityScale = 0;
            status = Status.Power;
            anim.Rebind();
            this.enabled = false;
        }
        private void OnShinesparkNone()
        {
            ResetState();
            if (status != Status.Hurt)
                status = Status.Normal;

            groundChecker.canCheckGround = true;
        }
        public void SetDamageState(Vector2 knockBackForce)
        {
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.SetFire(false);
            status = Status.Hurt;
            rb.velocity = Vector2.zero;
            groundChecker.canCheckGround = false;
            if (!onMorphball)
                anim.SetTrigger("Hitted");

            if (!groundOverHead)
                rb.AddForce(knockBackForce);

            Invoke(nameof(RestoreValuesAfterHit), 0.33f);
        }
        public void OnStickyToWall(bool enabled)
        {
            PlayerControllerInput.instance.SetActiveHorizontal(enabled);
            if (!enabled)
                xInput = 0;
        }
        public void AfterCrystalFlash()
        {
            ResetState();
            handCannon.OnStand?.Invoke();
            groundState = GroundState.Stand;
            anim.Rebind();
            groundChecker.FirstAir();
            jumpController.isFalling = true;
            AnimStates();
        }
        public void ResetState()
        {
            CancelInvoke();
            StopAllCoroutines();
            xInput = yInput = 0;
            aim.ResetAim();
            rb.velocity = Vector2.zero;
            handCannon.fireType = ShootMode.None;
            if (!onMorphball)
            {
                handCannon.OnStand?.Invoke();
                groundState = GroundState.Stand;
                anim.Rebind();
            }

            AnimStates();
            anim.SetFloat("AnimSpeed", slow);
        }
        public void SetTransformCenter(Vector3 vector) => transform.position = vector;
        public void MoveOnCrouchAnimation()
        {
            if (isCrouched)
                StartedHorizontal();
        }
        public void RestoreValuesAfterHit()
        {
            status = Status.Normal;
            if (groundOverHead && !onMorphball)
                handCannon.OnStand?.Invoke();

            PlayerControllerInput.instance.Enable();
            handCannon.TryResetAfterPlayerHurt();
            groundChecker.canCheckGround = enabled = true;
        }
        public void Freeze(bool freeze)
        {
            gameObject.GetChild(0).GetComponent<AudioSource>().mute = freeze;
            if (freeze)
            {
                xInput = yInput = 0;
                PlayerControllerInput.instance.Disable();
                HandCannonInput.instance.Disable();
                rb.bodyType = RigidbodyType2D.Static;
                anim.enabled = this.enabled = false;
            }
            else
            {
                anim.enabled = this.enabled = true;
                PlayerControllerInput.instance.Enable();
                HandCannonInput.instance.Enable();
                rb.bodyType = RigidbodyType2D.Dynamic;
            }
        }

        private void DoMorph()
        {
            if (!isLandingOnGround)
            {
                groundState = GroundState.Morphball;
                aim.ResetAim();
                anim.SetTrigger("DoMorph");
            }
        }
        public void RestartShineAfterSlope()
        {

        }
        public void StopRun()
        {
            StartCoroutine(nameof(DecreaseSpeedBoost));
            runningState = RunningState.Default;
            shinespark.CancelCharge();
            powerState.currentPower = PowerState.None;
        }
        public float RunningVelocity(float xInput, float slow) => xInput * (currentSpeed * slow) * Time.deltaTime;
        public float MoonWalkVelocity(float xInput, float slow) => xInput * (currentSpeed / 3 * slow) * Time.deltaTime;
        public void SetSpeedToDefault() => maxSpeed = runningSpeed;
        public void SetSpeedToBooster() => maxSpeed = speedBooster;
        public void RecoverSpeedBooster()
        {
            if (isMoving)
            {
                currentSpeed = speedBooster;
                runningState = RunningState.Running;
            }
        }

        public void Run(float xInput, float slow)
        {
            if (xInput == 0)
            {
                StopRun();
            }
            if (runningState != RunningState.Running)
                currentSpeed = speed;
            else
            if (isRunning && slow == 1)
            {
                currentSpeed += speedIncreaseOverTime;
                if (currentSpeed >= maxSpeed)
                    currentSpeed = maxSpeed;

                if (currentSpeed >= speedBooster)
                {
                    powerState.currentPower = PowerState.SpeedBooster;
                    shinespark.StartTail();
                }
                else
                    powerState.currentPower = PowerState.None;
            }
        }
        public void OnRun(InputAction.CallbackContext context)
        {
            if (onStand && runningState == RunningState.Default)
                runningState = RunningState.Running;
        }
        public void OnRunCanceled(InputAction.CallbackContext context)
        {
            StopRun();
        }

        #region Aim methods

        private void AimUpWhenCrouch()
        {
            if (!groundOverHead)
            {
                anim.SetTrigger("DoStand");
                handCannon.OnStand?.Invoke();
            }
        }
        private void AimUpAtMorph()
        {
            if (!groundOverHead)
            {
                aim.DoAimUp();
                groundState = GroundState.Unmorph;
                handCannon.OnStand?.Invoke();
                CancelHorizontalDelayed();
            }
        }
        private void AimUpOnAir()
        {
            if (groundOverHead)
                return;

            if (!onMorphball)
            {
                handCannon.OnStand?.Invoke();
                aim.DoAimUp();
            }
            else
            {
                aim.DoAimUp();
                groundState = GroundState.Stand;
                handCannon.OnStand?.Invoke();
            }
        }
        private void CheckAimDown()
        {
            if (!isGrounded)
            {
                groundState = GroundState.Stand;
                aim.DoAimDown();
                return;
            }

            switch (groundState)
            {
                case GroundState.Stand:
                    if (!isMoving)
                    {
                        anim.SetTrigger("DoCrouch");
                        handCannon.OnStand?.Invoke();
                    }
                    if (onSpeedBooster)
                        CrouchOnSpeedBooster();

                    break;
                case GroundState.Crouched:
                    DoMorph();
                    break;
            }
        }

        private void CheckAimUp()
        {
            if (isGrounded)
            {
                switch (groundState)
                {
                    case GroundState.Stand:
                        aim.AimUpWhenIdle(isMoving);
                        break;
                    case GroundState.Crouched:
                        AimUpWhenCrouch();
                        break;
                    case GroundState.Morphball:
                        AimUpAtMorph();
                        break;
                }
                return;
            }

            shinespark.TryUpShineSpark(anim);

            AimUpOnAir();
        }

        private void DoAngleAim(int v)
        {
            if (onMorphball)
            {
                MorphAngleAim();
                return;
            }

            if (v == 1)
            {
                bool angleAimUp = aim.DoAngleAimUp();
                if (angleAimUp) shinespark.TryAngleShineSpark(leftLook, anim);
            }
            else
            {
                aim.DoAngleAimDown();
            }

            void MorphAngleAim()
            {
                groundState = GroundState.Unmorph;
                if (isGrounded)
                    CancelHorizontalDelayed();
                if (v == 1) aim.DoAngleAimUp();
                else aim.DoAngleAimDown();
            }
        }
        private void CrouchOnSpeedBooster()
        {
            shinespark.SparkState = SparkSate.Charged;
            CancelHorizontalDelayed();
            anim.SetTrigger("DoCrouch");
            handCannon.OnStand?.Invoke();
        }
        #endregion
        public void OnLeft(bool value)
        {
            leftLook = value;
            transform.eulerAngles = value ? new Vector2(0, 180) : new Vector2(0, 0);
        }
        #endregion
        public void OnHorizontalStart(InputAction.CallbackContext context)
        {
            xInput = (int)context.ReadValue<float>();
            if (groundState != GroundState.MoonWalk)
            {
                if (Time.timeScale > 0) StartedHorizontal();
                else PlayerControllerInput.instance.AddToUnscaledActions(2, StartedHorizontal);
            }
        }
        public void OnHorizontalCancel(InputAction.CallbackContext context)
        {
            xInput = (int)context.ReadValue<float>();
            if (groundState != GroundState.MoonWalk)
            {
                if (Time.timeScale > 0) CancelHorizontalDelayed();
                else PlayerControllerInput.instance.AddToUnscaledActions(0, CancelHorizontalDelayed);
            }
        }
        void CancelHorizontalDelayed()
        {
            StopCoroutine(nameof(DecreaseSpeed));
            StopCoroutine(nameof(IncreaseSpeed));
            StartCoroutine(nameof(DecreaseSpeed));
            aim.HorizontalCanceled();
        }

        private IEnumerator IncreaseSpeed()
        {
            float timeElapsed = 0f;
            float dir = xInput;
            while (timeElapsed < maxDelay && xInput > -1 && xInput < 1)
            {
                float t = timeElapsed / maxDelay;
                xInput = Mathf.Lerp(0, dir, t);
                timeElapsed += Time.deltaTime;
                yield return null;
            }
            xInput = Mathf.Sign(xInput);

        }
        private IEnumerator DecreaseSpeed()
        {
            float timeElapsed = 0f;
            float dir = xInput;

            while (timeElapsed < maxDelay)
            {
                float t = timeElapsed / maxDelay;
                xInput = Mathf.Lerp(dir, 0, t);
                timeElapsed += Time.deltaTime;
                yield return null;
            }
            xInput = 0;
        }
        private IEnumerator DecreaseSpeedBoost()
        {
            while (currentSpeed > speed)
            {
                currentSpeed -= speedIncreaseOverTime;
                yield return null;
            }
            currentSpeed = speed;
        }
        public void StartedHorizontal()
        {
            aim.StopAim();
            StopCoroutine(nameof(DecreaseSpeed));
            StopCoroutine(nameof(IncreaseSpeed));
            if (xInput < 0 && !leftLook) OnLeft(true);
            else if (xInput > 0 && leftLook) OnLeft(false);
            shinespark.TrySetDirection(xInput, anim);

            StartCoroutine(nameof(IncreaseSpeed));
            //fix a bug
            if (groundState == GroundState.Unmorph)
            {
                PlayerControllerInput.instance.SetActiveJump(true);
                groundState = GroundState.Stand;
            }

            if (onStand && isMoving && shinespark.SparkState == SparkSate.None)
                StopRun();

            if (isCrouched)
            {
                anim.SetTrigger("DoStand");
                // groundState = GroundState.Stand;
            }

            if (shinespark.SparkState != SparkSate.Charged && isCrouched && !groundOverHead)
                handCannon.OnStand?.Invoke();

        }
        public void OnVerticalStart(InputAction.CallbackContext context)
        {
            yInput = (int)context.ReadValue<float>();
            if (context.started && !jumpController.sticky)
            {
                if (Time.timeScale > 0) StartedAction();
                else PlayerControllerInput.instance.AddToUnscaledActions(3, StartedAction);
            }

            void StartedAction()
            {
                if (yInput > 0f) CheckAimUp();
                else if (yInput < 0f) CheckAimDown();
            }
        }
        public void OnVerticalCancel(InputAction.CallbackContext context)
        {
            yInput = (int)context.ReadValue<float>();
            if (context.canceled)
            {
                if (Time.timeScale > 0) CanceledAction();
                else PlayerControllerInput.instance.AddToUnscaledActions(1, CanceledAction);
            }

            void CanceledAction()
            {
                aim.CancelAim();
            }
        }
        public void OnMorphball(InputAction.CallbackContext context)
        {
            if (context.started && !onMorphball && Time.timeScale > 0)
                DoMorph();
        }

        public void OnAngleAimUpStart(InputAction.CallbackContext context)
        {
            if (!jumpController.sticky)
                DoAngleAim(1);
        }
        public void OnAngleAimUpCancel(InputAction.CallbackContext context)
        {
            aim.AngleAimUpCanceled();
        }
        public void OnAngleAimDownStart(InputAction.CallbackContext context)
        {
            if (!jumpController.sticky)
                DoAngleAim(-1);
        }
        public void OnAngleAimDownCancel(InputAction.CallbackContext context)
        {
            aim.AngleAimDownCanceled();
        }

        public void OnMoonWalkStart(InputAction.CallbackContext context)
        {
            if (context.started && context.interaction is HoldInteraction
                && onStand && !isMoving && isGrounded && aim.aimUpDown == 0)
            {
                groundState = GroundState.MoonWalk;
            }
        }
        public void OnMoonWalkCancel(InputAction.CallbackContext context)
        {
            if (context.canceled)
            {
                groundState = GroundState.Stand;
                if (isMoving)
                    if (xInput < 0 && !leftLook) OnLeft(true);
                    else if (xInput > 0 && leftLook) OnLeft(false);
            }
        }

        public void ApplySlow(float newSlow)
        {
            if (!skinSwapper.isUsingGravity)
                slow = newSlow;
        }

        public void RevokeSlow()
        {
            slow = 1;
        }
    }
    public enum RunningState
    {
        Default, Running
    }
    public enum Status
    {
        Normal = 0, Power = 1, Hurt = 2
    }
    public enum GroundState
    {
        Crouched, Morphball, Stand, Land, Event, Unmorph, MoonWalk, Transition
    }
}