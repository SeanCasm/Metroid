using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using MetroidDX.GameInput;
using MetroidDX.Events;
using UnityEngine.InputSystem.Interactions;
using MetroidDX.Game.UI;
using MetroidDX.Data;
using System;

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
        [SerializeField] float speedBooster = 140;
        [SerializeField] float maxSpeed;
        [SerializeField, Range(0.14f, 10)] float speedIncreaseOverTime = 1.5f;
        [Header("References")]
        [SerializeField] JumpController jumpController;
        [SerializeField] SkinSwapper skinSwapper;
        [SerializeField] Shinespark shinespark;
        [SerializeField] HandCannon handCannon;
        [SerializeField] BoxCollider2D edge;
        [SerializeField] SpriteRenderer spriteRenderer;
        public CapsuleCollider2D capsule;
        private float currentSpeed;
        public bool OnSpeedBooster => currentSpeed == speedBooster;
        public RunningState RunningState { get; set; } = RunningState.Default;
        public bool IsRunning => RunningState == RunningState.Running;
        public bool IsAiming => aim.IsAiming;
        private float yInput = 0, spriteCenter, xInput = 0;
        private float slow = 1, xVelocity = 0;
        private bool isGrounded = true;
        private PlayerPowerState powerState;
        private Animator anim;
        public GroundState GroundState { get; set; } = GroundState.Stand;
        public GroundState NextGroundState { get; set; } = GroundState.None;
        public Status Status { get; set; } = Status.Normal;
        public bool IsMoving => xInput != 0;
        public bool IsCrouched => GroundState == GroundState.Crouched;
        public bool IsMorphballed => GroundState == GroundState.Morphball;
        public bool IsStanded => GroundState == GroundState.Stand;
        public bool IsLanding => GroundState == GroundState.Land;
        public bool IsMoonwalking => GroundState == GroundState.MoonWalk && IsMoving;
        public bool CanStickToWall => IsMorphballed && CanStick && !isGrounded;
        private bool groundOverHead;
        public bool CanStick { get; set; } = false;
        public bool LeftLook { get; set; }
        private bool IsTransitionating => NextGroundState != GroundState.None;
        private Rigidbody2D rigid;
        public Action Interactions { get; set; }
        private Aim aim;
        private int morph = Animator.StringToHash("Morph");
        private int run = Animator.StringToHash("Run");
        private int crouch = Animator.StringToHash("Crouch");
        private int idle = Animator.StringToHash("Idle");
        private int grounded = Animator.StringToHash("IsGrounded");
        private int moonWalk = Animator.StringToHash("MoonWalk");
        private int stand = Animator.StringToHash("Stand");
        private int save = Animator.StringToHash("Save");
        private int angleAim = Animator.StringToHash("AngleAim");
        private int animSpeed = Animator.StringToHash("AnimSpeed");
        private int upDown = Animator.StringToHash("UpDown");
        private int velY = Animator.StringToHash("VelY");
        private int toCrouch = Animator.StringToHash("ToCrouch");
        private int standAUCrouch = Animator.StringToHash("StandAUCrouch");
        private int standADCrouch = Animator.StringToHash("StandADCrouch");
        private int crouchUp = Animator.StringToHash("_CrouchUp");
        private int toMorph = Animator.StringToHash("ToMorph");
        private int unMorph = Animator.StringToHash("Unmorph");
        public Vector3 TransformCenter => jumpController.JumpType == JumpType.Moving
                ? transform.position
                : new Vector3(transform.position.x, transform.position.y + spriteCenter);
        #endregion
        #region Unity methods
        void Start()
        {
            rigid = GetComponent<Rigidbody2D>();
            anim = GetComponentInChildren<Animator>();
            powerState = GetComponent<PlayerPowerState>();
            currentSpeed = speed;
            maxSpeed = speed;
            aim = new Aim(CheckAimUp);
        }
        private void OnEnable()
        {
            PlayerEvents.current.OnDownflash += CheckDownKey;
        }
        private void OnDisable()
        {
            PlayerEvents.current.OnDownflash -= CheckDownKey;
        }
        void Update()
        {
            if (Time.timeScale > 0)
                FrameActions();
        }

        void FixedUpdate()
        {
            if (Status != Status.Hurt && Time.timeScale > 0)
                CalculatePhysics();
        }
        void LateUpdate()
        {
            if (powerState.currentPower != PowerState.Shinespark)
                CapsulePosition();

            if (Time.timeScale > 0)
            {
                AnimStates();
            }
        }

        #endregion
        private bool CheckDownKey() => yInput < 0;
        public void RecoverSpeed() => slow = 1;
        public void SetNextGroundState()
        {
            GroundState = NextGroundState;
            switch (NextGroundState)
            {
                case GroundState.Crouched:
                    anim.Play("Crouched", 0, 0);
                    CancelHorizontalDelayed();
                    break;
                case GroundState.Stand:
                    if (IsMoving) anim.Play("Walk", 0, 0);
                    else anim.Play("Idle", 0, 0);
                    CancelHorizontalDelayed();
                    break;
                case GroundState.Morphball:
                    anim.Play("Morphball", 0, 0);
                    break;
            }
            AnimStates();
            NextGroundState = GroundState.None;
        }
        private void StartCrouchAnim() => anim.Play(toCrouch, 0, 0);
        private void StartCrouchAUAnim() => anim.Play(standAUCrouch, 0, 0);
        private void StartCrouchADAnim() => anim.Play(standADCrouch, 0, 0);
        private void StartCrouchUpAnim() => anim.Play(crouchUp, 0, 0);
        private void StartMorphAnim() => anim.Play(toMorph, 0, 0);
        private void StartUnmorphAnim() => anim.Play(unMorph, 0, 0);

        private void CapsulePosition()
        {
            float y = spriteRenderer.bounds.size.y;
            spriteCenter = y / 2;
            capsule.transform.localPosition = new(0, spriteCenter + .026f);
            capsule.size = new Vector2(.075f, y - 0.026f);
            edge.transform.position = new(capsule.bounds.center.x, capsule.bounds.min.y + edge.size.y / 2);
        }
        private void FrameActions()
        {
            groundOverHead = groundChecker.groundOverHead;
            xVelocity = IsMoonwalking
                ? MoonWalkVelocity(xInput, slow)
                : RunningVelocity(xInput, slow);

            groundChecker.CheckGround(xInput, OnGroundLand);
            isGrounded = groundChecker.isGrounded;

            if (Status == Status.Hurt || GroundState == GroundState.Save)
                return;

            if (GroundState == GroundState.MoonWalk)
            {
                if (LeftLook && xInput < 0) OnLeft(false);
                else if (!LeftLook && xInput > 0) OnLeft(true);
            }

            if (shinespark.SparkState != SparkSate.Spark)
            {
                if (isGrounded) OnGround();
                else jumpController.OnAir();

                jumpController.XInput = xInput;
            }

        }
        private void CalculatePhysics()
        {
            if (isGrounded && !IsLanding)
                rigid.velocity = groundChecker.OnGroundMovement(xVelocity);
            else if (!isGrounded && !IsLanding)
                rigid.velocity = jumpController.AirMovement(xVelocity * .7f, slow);

            if (isGrounded)
                rigid.gravityScale = xVelocity == 0 ? 0 : 1;
            else
                rigid.gravityScale = 1;
        }
        public void ElevatorExit()
        {
            Pause.current.Enable();
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
            anim.speed = 1;
        }
        public void OnElevator(Vector2 position)
        {
            FrontIdle(position);
            anim.Play("Saved", 0, 0);
            GroundState = GroundState.Save;
            anim.speed = 0;
        }
        public void OnSave(Vector2 position, float time = 3)
        {
            FrontIdle(position);
            anim.Play("Save", 0, 0);
            GroundState = GroundState.Save;
            Invoke("StopAnimation", time);
        }
        public void OnWarp()
        {
            rigid.velocity = Vector2.zero;
            RevokeSlow();
            enabled = false;
        }
        private void FrontIdle(Vector2 position)
        {
            ResetState();
            jumpController.ResetState();
            PlayerControllerInput.instance.Disable();
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            SetTransformCenter(position);
            rigid.velocity = Vector2.zero;
        }
        /// <summary>
        /// Animation event.
        /// </summary>
        public void StopAnimation()
        {
            GroundState = GroundState.Stand;
            anim.Play("Saved", 0, 0);
            Pause.current.Enable();
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
        }

        #region On ground methods
        void OnGround()
        {
            Run(xInput, slow);
        }
        private void StartIncreaseSpeed() => StartCoroutine(nameof(IncreaseSpeed));

        internal void OnGroundLand()
        {
            aim.StopAimDown();

            if (IsMorphballed)
                return;

            if (IsMoving)
            {
                xInput *= 0.9f;
                if (!IsAiming)
                {
                    Land();
                    return;
                }
                GroundState = GroundState.Stand;

                if (aim.angleAim > 0)
                    anim.Play("WalkAU", 0, 0);
                else if (aim.angleAim < 0)
                    anim.Play("WalkAD", 0, 0);
                StartIncreaseSpeed();
            }
            else
            {
                if (!IsAiming && !handCannon.PreparedToShoot)
                {
                    Land();
                    return;
                }
            }
            handCannon.InvokeOnStand();


            void Land()
            {
                GroundState = GroundState.Land;
                if (jumpController.IsAirShooting)
                    anim.Play("LandShoot", 0, 0);
                else
                    anim.Play("Land", 0, 0);
            }
        }
        #endregion
        private void AnimStates()
        {
            bool isRunning = isGrounded && IsMoving && !groundChecker.wallInFront;
            bool isIdle = isGrounded && (!IsMoving || groundChecker.wallInFront);

            anim.SetBool(morph, IsMorphballed);
            anim.SetBool(run, isRunning && GroundState == GroundState.Stand);
            anim.SetBool(crouch, IsCrouched);
            anim.SetBool(idle, isIdle); //idle
            anim.SetBool(grounded, isGrounded);
            anim.SetBool(moonWalk, IsMoonwalking);
            anim.SetBool(stand, IsStanded && isIdle);
            anim.SetBool(save, GroundState == GroundState.Save);

            (int id, bool condition) = handCannon.AnimStates();
            anim.SetBool(id, condition || jumpController.IsAirShooting);

            anim.SetFloat(animSpeed, slow);
            anim.SetFloat(velY, rigid.velocity.y);

            jumpController.AnimStates(anim, IsAiming, IsMorphballed);
            aim.AnimStates(anim, angleAim, upDown);
        }
        #region Public methods

        private void OnShinesparkFull()
        {
            rigid.gravityScale = 0;
            Status = Status.Power;
            anim.Rebind();
            this.enabled = false;
        }
        private void OnShinesparkNone()
        {
            ResetState();
            if (Status != Status.Hurt)
                Status = Status.Normal;

        }
        public void SetDamageState(Vector2 knockBackForce, bool stunned = false)
        {
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.SetFire(false);
            Status = Status.Hurt;
            rigid.velocity = Vector2.zero;
            StopRun();

            if (!groundOverHead && knockBackForce != Vector2.zero)
                rigid.AddForce(knockBackForce);

            if (!IsMorphballed)
            {
                GroundState = GroundState.Stand;
                anim.SetTrigger("Hitted");
            }
            if (IsMorphballed)
                GroundState = GroundState.Morphball;

            if (stunned)
                Stun();
            else
                Invoke(nameof(RestoreValuesAfterHit), 0.33f);
        }
        public void SetDeathState()
        {
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.SetFire(false);
            Status = Status.Hurt;
            rigid.velocity = Vector2.zero;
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
            handCannon.InvokeOnStand();
            GroundState = GroundState.Stand;
            anim.Rebind();
            groundChecker.FirstAir();
            jumpController.IsFalling = true;
            AnimStates();
        }
        public void ResetState()
        {
            CancelInvoke();
            StopAllCoroutines();
            xInput = yInput = 0;
            aim.ResetAim();
            rigid.velocity = Vector2.zero;
            handCannon.fireType = ShootMode.None;
            if (!IsMorphballed)
            {
                handCannon.InvokeOnStand();
                GroundState = GroundState.Stand;
                anim.Rebind();
            }

            AnimStates();
            anim.SetFloat("AnimSpeed", slow);
        }
        public void SetTransformCenter(Vector3 vector) => transform.position = vector;
        public void MoveOnCrouchAnimation()
        {
            if (IsCrouched && xInput != 0)
                StartedHorizontal();
        }
        public void RestoreValuesAfterHit()
        {
            Status = Status.Normal;
            if (groundOverHead && !IsMorphballed)
                handCannon.InvokeOnStand();

            PlayerControllerInput.instance.Enable();
            handCannon.TryResetAfterPlayerHurt();
            enabled = true;
        }
        private IEnumerator WaitForLandOnGroundAfterHurt()
        {
            yield return new WaitForSeconds(.25f);
            Status = Status.Stun;
            yield return new WaitUntil(() => isGrounded);
            rigid.velocity = Vector2.zero;
            anim.Play("Stun", 0, 0);
            yield return new WaitForSeconds(2);
            if (groundChecker.groundOverHead)
            {
                anim.Play(crouch);
                GroundState = GroundState.Crouched;
            }
            else
            {
                anim.Play("Stun_recover", 0, 0);
                GroundState = GroundState.Stand;
            }
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            RestoreValuesAfterHit();
        }
        private void EnableMovement()
        {
            this.enabled = true;
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
            rigid.bodyType = RigidbodyType2D.Dynamic;
        }
        private void StopMovement()
        {
            xInput = yInput = 0;
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            rigid.bodyType = RigidbodyType2D.Static;
            this.enabled = false;
        }
        public void CatchByEnemy(bool c, Transform enemy = null)
        {
            anim.Rebind();
            gameObject.GetChild(0).GetComponent<AudioSource>().mute = c;
            if (c)
            {
                transform.SetParent(enemy, true);
                StopMovement();
                anim.Play("Fall", 0, 0);
            }
            else
            {
                EnableMovement();
                transform.SetParent(null);
            }
        }
        public void Freeze(bool freeze)
        {
            gameObject.GetChild(0).GetComponent<AudioSource>().mute = freeze;
            if (freeze)
            {
                StopMovement();
                anim.enabled = false;
            }
            else
            {
                EnableMovement();
                anim.enabled = true;
            }
        }

        private void DoMorph()
        {
            if (!IsTransitionating)
            {
                NextGroundState = GroundState.Morphball;
                StartMorphAnim();
                aim.ResetAim();
            }
        }
        public void EnableAfterMainScene()
        {
            SetTransformCenter(RuntimeData.instance.GetSpawnPosition());
            anim.Play("Idle", 0, 0);
            rigid.bodyType = RigidbodyType2D.Dynamic;
            PlayerControllerInput.instance.Enable();
        }
        public void StopRun()
        {
            StartCoroutine(nameof(DecreaseSpeedBoost));
            RunningState = RunningState.Default;
            shinespark.CancelCharge();
            powerState.currentPower = PowerState.None;
        }
        private void Stun() => StartCoroutine(nameof(WaitForLandOnGroundAfterHurt));

        public float RunningVelocity(float xInput, float slow) => xInput * (currentSpeed * slow);
        public float MoonWalkVelocity(float xInput, float slow) => xInput * (currentSpeed / 3 * slow);
        public void SetSpeedToDefault() => maxSpeed = runningSpeed;
        public void SetSpeedToBooster() => maxSpeed = speedBooster;
        public void RecoverSpeedBooster()
        {
            if (IsMoving)
            {
                currentSpeed = speedBooster;
                RunningState = RunningState.Running;
            }
        }

        public void Run(float xInput, float slow)
        {
            if (xInput == 0)
            {
                StopRun();
            }
            if (!IsRunning)
                currentSpeed = speed;
            else
            if (IsRunning && slow == 1)
            {
                currentSpeed += speedIncreaseOverTime * Time.deltaTime;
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
            if (IsStanded && RunningState == RunningState.Default)
                RunningState = RunningState.Running;
        }
        public void OnRunCanceled(InputAction.CallbackContext context)
        {
            StopRun();
        }

        #region Aim methods
        private void AimUpOnAir()
        {
            if (groundOverHead)
                return;

            if (!IsMorphballed)
            {
                handCannon.InvokeOnStand();
                aim.DoAimUp();
            }
            else
            {
                aim.DoAimUp();
                GroundState = GroundState.Stand;
                handCannon.InvokeOnStand();
            }
        }
        private void CheckAimDown()
        {
            if (!isGrounded)
            {
                GroundState = GroundState.Stand;
                aim.DoAimDown();
                return;
            }

            switch (GroundState)
            {
                case GroundState.Stand:
                    if (!IsMoving)
                    {
                        HandleCrouchAnim(false);
                        handCannon.InvokeOnStand();
                    }
                    if (OnSpeedBooster)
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
                switch (GroundState)
                {
                    case GroundState.Stand:
                        aim.AimUpWhenIdle(IsMoving);
                        break;
                    case GroundState.Crouched:
                        if (!groundOverHead && !IsTransitionating)
                        {
                            HandleCrouchAnim(true);
                            handCannon.InvokeOnStand();
                        }
                        break;
                    case GroundState.Morphball:
                        if (!groundOverHead && !IsTransitionating)
                        {
                            aim.DoAimUp();
                            NextGroundState = GroundState.Crouched;
                            StartUnmorphAnim();
                            handCannon.InvokeOnStand();
                            if (!IsMoving)
                                CancelHorizontalDelayed();
                        }
                        break;
                }
                return;
            }

            shinespark.TryUpShineSpark(anim);

            AimUpOnAir();
        }

        private void DoAngleAim(int v)
        {
            if (v == 0)
                return;
            if (IsMorphballed)
            {
                if (!groundOverHead)
                {
                    if (isGrounded)
                    {
                        CancelHorizontalDelayed();
                        NextGroundState = GroundState.Crouched;
                    }
                    else
                        NextGroundState = GroundState.Stand;

                    StartUnmorphAnim();
                    handCannon.InvokeOnStand();
                }

                if (v == 1) aim.DoAngleAimUp();
                else aim.DoAngleAimDown();

                return;
            }

            if (v == 1)
            {
                bool angleAimUp = aim.DoAngleAimUp();
                if (angleAimUp) shinespark.TryAngleShineSpark(LeftLook, anim);
            }
            else
            {
                aim.DoAngleAimDown();
            }

        }
        private void CrouchOnSpeedBooster()
        {
            shinespark.SparkState = SparkSate.Charged;
            HandleCrouchAnim(false);
            CancelHorizontalDelayed();
            handCannon.InvokeOnStand();
        }
        #endregion
        public void OnLeft(bool value)
        {
            LeftLook = value;
            transform.eulerAngles = value ? new Vector2(0, 180) : new Vector2(0, 0);
        }
        #endregion
        public void OnHorizontalStart(InputAction.CallbackContext context)
        {
            xInput = (int)context.ReadValue<float>();
            if (!IsMoonwalking && !IsTransitionating)
            {
                if (Time.timeScale > 0) StartedHorizontal();
                else PlayerControllerInput.instance.AddToUnscaledActions(2, StartedHorizontal);
            }
        }
        public void OnHorizontalCancel(InputAction.CallbackContext context)
        {
            xInput = (int)context.ReadValue<float>();
            if (!IsMoonwalking)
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
        private void HandleCrouchAnim(bool up)
        {
            if (IsTransitionating)
                return;
            switch (GroundState)
            {
                case GroundState.Morphball:
                    NextGroundState = GroundState.Crouched;
                    break;
                case GroundState.Crouched:
                    if (up)
                        NextGroundState = GroundState.Stand;
                    else
                        NextGroundState = GroundState.Morphball;
                    break;
                case GroundState.Stand:
                    if (!up)
                        NextGroundState = GroundState.Crouched;
                    break;
            }


            if (aim.angleAim > 0)
                StartCrouchAUAnim();
            else if (aim.angleAim < 0)
                StartCrouchADAnim();
            else if (aim.aimUpDown > 0)
                StartCrouchUpAnim();
            else if (!IsAiming)
                StartCrouchAnim();
        }
        public void StartedHorizontal()
        {
            aim.StopAim();
            StopCoroutine(nameof(DecreaseSpeed));
            StopCoroutine(nameof(IncreaseSpeed));
            print(xInput);
            if (xInput < 0 && !LeftLook) OnLeft(true);
            else if (xInput > 0 && LeftLook) OnLeft(false);

            shinespark.TrySetDirection(xInput, anim);

            StartIncreaseSpeed();

            if (IsStanded && IsMoving && shinespark.SparkState == SparkSate.None)
                StopRun();

            if (IsCrouched)
                HandleCrouchAnim(true);

            if (shinespark.SparkState != SparkSate.Charged && IsCrouched && !groundOverHead)
                handCannon.InvokeOnStand();

        }
        public void OnVerticalStart(InputAction.CallbackContext context)
        {
            yInput = (int)context.ReadValue<float>();
            if (!jumpController.Sticky)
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
            if (Time.timeScale > 0) CanceledAction();
            else PlayerControllerInput.instance.AddToUnscaledActions(1, CanceledAction);

            void CanceledAction()
            {
                aim.CancelAim();
            }
        }
        public void OnMorphball(InputAction.CallbackContext context)
        {
            if (context.started && !IsMorphballed && Time.timeScale > 0 && !IsLanding)
                DoMorph();
        }

        public void OnAngleAimUpStart(InputAction.CallbackContext context)
        {
            if (!jumpController.Sticky && !IsLanding)
                DoAngleAim(1);
        }
        public void OnAngleAimUpCancel(InputAction.CallbackContext context)
        {
            aim.AngleAimUpCanceled();
        }
        public void OnAngleAimDownStart(InputAction.CallbackContext context)
        {
            if (!jumpController.Sticky && !IsLanding)
                DoAngleAim(-1);
        }
        public void OnAngleAimDownCancel(InputAction.CallbackContext context)
        {
            aim.AngleAimDownCanceled();
        }

        public void OnMoonWalkStart(InputAction.CallbackContext context)
        {
            if (context.interaction is HoldInteraction && !IsLanding
                && IsStanded && !IsMoving && isGrounded && aim.aimUpDown == 0)
            {
                GroundState = GroundState.MoonWalk;
            }
        }
        public void OnInteract(InputAction.CallbackContext context)
        {
            Interactions?.Invoke();
        }
        public void OnMoonWalkCancel(InputAction.CallbackContext context)
        {
            GroundState = GroundState.Stand;
            if (IsMoving)
                if (xInput < 0 && !LeftLook) OnLeft(true);
                else if (xInput > 0 && LeftLook) OnLeft(false);
        }

        public void ApplySlow(float newSlow)
        {
            if (!skinSwapper.IsUsingGravity)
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
        Normal = 0, Power = 1, Hurt = 2, CrystalFlash, Stun
    }
    public enum GroundState
    {
        Crouched, Morphball, Stand, Land, Save, MoonWalk, None
    }
}