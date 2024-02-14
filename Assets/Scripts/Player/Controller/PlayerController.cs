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
        private bool IsAiming => aim.IsAiming;
        private float yInput = 0, spriteCenter, xInput = 0;
        private float slow = 1, xVelocity = 0;
        private bool isGrounded = true;
        private PlayerPowerState powerState;
        private Animator anim;
        public GroundState GroundState { get; set; } = GroundState.Stand;
        private GroundState NextState = GroundState.None;
        public Status Status { get; set; } = Status.Normal;
        public bool IsMoving => xInput != 0;
        public bool IsCrouched => GroundState == GroundState.Crouched;
        public bool IsMorphballed => GroundState == GroundState.Morphball;
        public bool IsStanded => GroundState == GroundState.Stand;
        public bool IsLanding => GroundState == GroundState.Land;
        private bool InTransition => NextState != GroundState.None;
        private bool IsMoonwalking => GroundState == GroundState.MoonWalk && IsMoving;
        public bool CanStickToWall => IsMorphballed && CanStick && !isGrounded;
        private bool groundOverHead, moonWalkActivated;
        public bool CanStick { get; set; } = false;
        public bool LeftLook { get; set; }
        private Rigidbody2D rigid;
        public Action Interactions { get; set; }
        private Aim aim;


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
                AnimStates();
        }

        #endregion
        private bool CheckDownKey() => yInput < 0;
        public void RecoverSpeed() => slow = 1;
        public void SetNextStateAfterTransition()
        {
            if (IsLanding)
            {
                if (IsMoving)
                {
                    if (aim.angleAim > 0)
                        anim.Play("WalkAU", 0, 0);
                    else if (aim.angleAim < 0)
                        anim.Play("WalkAD", 0, 0);
                    else
                        anim.Play("Walk", 0, 0);
                }
                else
                {
                    anim.Play("Quiet", 0, 0);
                }
            }
            GroundState = NextState;
            NextState = GroundState.None;
        }
        private void PlayAnimationByHash(int hash)
        {
            anim.Play(hash, 0, 0);
            CheckNextState(hash, false);
        }
        private void PlayMidAnimationByHash(int hash, bool standUp)
        {
            anim.Play(hash, 0, 0);
            CheckNextState(hash, standUp);
        }
        private void CheckNextState(int hash, bool standUp = true)
        {
            if (hash == AnimatorHashes.Anim_StandADCrouch
                || hash == AnimatorHashes.Anim_StandAUCrouch
            )
                NextState = standUp ? GroundState.Stand : GroundState.Crouched;
            else if (hash == AnimatorHashes.Anim_ToMorph)
                NextState = standUp ? GroundState.Crouched : GroundState.Morphball;
            else if (hash == AnimatorHashes.Anim_ToCrouch)
                NextState = standUp ? GroundState.Stand : GroundState.Crouched;
            else if (hash == AnimatorHashes.Anim_LandShoot
                || hash == AnimatorHashes.Anim_Land)
                NextState = GroundState.Stand;
            else if (hash == AnimatorHashes.Anim_UnMorph)
            {
                if (isGrounded)
                    NextState = GroundState.Crouched;
                else
                    NextState = GroundState.Stand;
            }

        }
        private void CancelOnCrouchSpeed()
        {
            StopCoroutine(nameof(DecreaseSpeed));
            StopCoroutine(nameof(IncreaseSpeed));
            xInput = 0;
        }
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

            groundChecker.CheckGround(xInput);
            isGrounded = groundChecker.isGrounded;

            if (Status == Status.Hurt || GroundState == GroundState.Save)
                return;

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
        public void CancelMoonWalkingOnJump()
        {
            if (IsMoonwalking)
            {
                GroundState = GroundState.Stand;
                HorizontalMovement();
            }
        }
        public void ElevatorExit()
        {
            Pause.current.Enable();
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
            anim.speed = 1;
        }
        private void SetGroundStateSave(Vector2 position)
        {
            FrontIdle(position);
            GroundState = GroundState.Save;
            anim.Play("Save", 0, 0);
            GroundState = GroundState.Save;
            AnimStates();
        }
        public void OnElevator(Vector2 position)
        {
            SetGroundStateSave(position);
            anim.speed = 0;
        }
        public void OnSave(Vector2 position, float time = 3)
        {
            SetGroundStateSave(position);
            Invoke(nameof(StopAnimation), time);
        }
        public void OnWarp()
        {
            rigid.velocity = Vector2.zero;
            RevokeSlow();
            enabled = false;
        }
        private void FrontIdle(Vector2 position)
        {
            jumpController.StopJump();
            jumpController.ResetState();
            ResetState();
            SetTransformCenter(position);
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
        }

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

        public void OnGroundLand()
        {
            if (IsMorphballed)
            {
                jumpController.OnLandGround();
                return;
            }

            if (IsMorphballed || Status == Status.Stun || Status == Status.Hurt)
                return;

            if (GroundState == GroundState.Save)
                return;

            GroundState = GroundState.Land;

            if (aim.angleAim == 1)
                PlayMidAnimationByHash(AnimatorHashes.Anim_StandAUCrouch, true);
            else if (aim.angleAim == -1)
                PlayMidAnimationByHash(AnimatorHashes.Anim_StandADCrouch, true);
            else if (aim.aimUpDown == 1)
                PlayMidAnimationByHash(AnimatorHashes.Anim_ToCrouch, true);
            else if (aim.aimUpDown == -1 || jumpController.IsAirShooting)
            {
                aim.StopAimDown();
                PlayMidAnimationByHash(AnimatorHashes.Anim_LandShoot, true);
            }
            else
                PlayMidAnimationByHash(AnimatorHashes.Anim_Land, true);

            handCannon.InvokeOnStand();
            jumpController.OnLandGround();
        }
        #endregion
        private void AnimStates()
        {
            anim.SetBool(AnimatorHashes.Param_Morph, IsMorphballed);
            anim.SetBool(AnimatorHashes.Param_Crouch, IsCrouched);
            anim.SetBool(AnimatorHashes.Param_Idle, !IsMoving || (groundChecker.wallInFront && isGrounded));
            anim.SetBool(AnimatorHashes.Param_IsGrounded, isGrounded);
            anim.SetBool(AnimatorHashes.Param_MoonWalk, IsMoonwalking);
            anim.SetBool(AnimatorHashes.Param_Stand, IsStanded);
            anim.SetBool(AnimatorHashes.Param_Save, GroundState == GroundState.Save);

            anim.SetBool(AnimatorHashes.Param_Shoot, handCannon.PreparedToShoot || jumpController.IsAirShooting);

            anim.SetFloat(AnimatorHashes.Param_AnimSpeed, slow);
            anim.SetFloat(AnimatorHashes.Param_VelY, rigid.velocity.y);

            jumpController.AnimStates(anim, IsAiming, IsMorphballed);
            aim.AnimStates(anim, AnimatorHashes.Param_AngleAim, AnimatorHashes.Param_UpDown);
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
        private IEnumerator ApplyKnockBack(int dir)
        {
            float time = .5f;
            while (time > 0)
            {
                rigid.AddForce(new Vector2(.15f * dir, .12f), ForceMode2D.Impulse);
                time -= Time.fixedDeltaTime;
                yield return new WaitForFixedUpdate();
            }
        }
        public void SetDamageState(int knockBackDirection, bool stunned = false)
        {
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.SetFire(false);
            Status = Status.Hurt;
            rigid.velocity = Vector2.zero;
            StopRun();

            if (!groundOverHead && knockBackDirection != 0)
                StartCoroutine(ApplyKnockBack(knockBackDirection));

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
            anim.SetFloat(AnimatorHashes.Param_AnimSpeed, slow);
        }
        public void SetTransformCenter(Vector3 vector) => transform.position = vector;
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
            jumpController.OnLandGround();
            rigid.velocity = Vector2.zero;
            PlayAnimationByHash(AnimatorHashes.Anim_Stun);
            yield return new WaitForSeconds(2);
            if (groundChecker.groundOverHead)
            {
                PlayAnimationByHash(AnimatorHashes.Anim_Crouched);
                GroundState = GroundState.Crouched;
            }
            else
            {
                PlayAnimationByHash(AnimatorHashes.Anim_StunRecover);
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
            if (IsMorphballed || IsLanding)
                return;

            aim.ResetAim();
            PlayMidAnimationByHash(AnimatorHashes.Anim_ToMorph, false);
        }
        public void EnableAfterMainScene()
        {
            SetTransformCenter(RuntimeData.instance.GetSpawnPosition());
            PlayAnimationByHash(AnimatorHashes.Anim_Quiet);
            capsule.enabled = true;
            rigid.bodyType = RigidbodyType2D.Dynamic;
            PlayerControllerInput.instance.Enable();
        }
        public void StopRun()
        {
            StartCoroutine(nameof(DecreaseSpeedBoost));
            RunningState = RunningState.Default;
            if (shinespark.SparkState != SparkSate.None)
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
                    HandleCrouchAnim(false);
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
                        if (!groundOverHead)
                        {
                            HandleCrouchAnim(true);
                            handCannon.InvokeOnStand();
                        }
                        break;
                    case GroundState.Morphball:
                        if (!groundOverHead)
                        {
                            HandleCrouchAnim(true);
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
            if (IsMorphballed)
            {
                if (!groundOverHead)
                {
                    if (isGrounded)
                        CancelHorizontalDelayed();
                    HandleCrouchAnim(true);
                    handCannon.InvokeOnStand();
                }

                if (v == 1) aim.DoAngleAimUp();
                else aim.DoAngleAimDown();
                return;
            }
            else if (v == 1)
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
            transform.eulerAngles = value ? transform.up * 180 : Vector2.zero;
        }
        #endregion
        public void OnHorizontalStart(InputAction.CallbackContext context)
        {
            xInput = (int)context.ReadValue<float>();
            if (Time.timeScale > 0) HorizontalMovement();
            else PlayerControllerInput.instance.AddToUnscaledActions(2, HorizontalMovement);
        }
        public void OnHorizontalCancel(InputAction.CallbackContext context)
        {
            xInput = (int)context.ReadValue<float>();

            if (Time.timeScale > 0) CancelHorizontalDelayed();
            else PlayerControllerInput.instance.AddToUnscaledActions(0, CancelHorizontalDelayed);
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
                if (groundChecker.wallInFront)
                    break;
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
        IEnumerator WaitForUnmorphToStanup()
        {
            xInput = 0;
            yield return new WaitUntil(() => IsCrouched);
            PlayMidAnimationByHash(AnimatorHashes.Anim_ToCrouch, true);
        }
        private void HandleCrouchAnim(bool standUp, bool twice = false)
        {
            switch (GroundState)
            {
                case GroundState.Morphball:
                    if (aim.angleAim != 0 && standUp && !twice)
                        AngleAimCrouchAnim(standUp);
                    else if (standUp && !twice)
                    {
                        PlayMidAnimationByHash(AnimatorHashes.Anim_UnMorph, true);
                        if (NextState == GroundState.Crouched)
                            StartCoroutine(WaitForUnmorphToStanup());

                    }
                    else if (standUp && twice)
                    {
                        PlayMidAnimationByHash(AnimatorHashes.Anim_UnMorph, true);
                        StartCoroutine(WaitForUnmorphToStanup());
                    }
                    break;
                case GroundState.Crouched:
                    if (aim.angleAim != 0 && standUp)
                        AngleAimCrouchAnim(standUp);
                    else if (standUp) PlayMidAnimationByHash(AnimatorHashes.Anim_ToCrouch, true);
                    else DoMorph();
                    break;
                case GroundState.Stand:
                    if (aim.angleAim != 0 && !standUp)
                        AngleAimCrouchAnim(standUp);
                    else if (!standUp) PlayMidAnimationByHash(AnimatorHashes.Anim_ToCrouch, false);
                    break;
            }
        }
        private void AngleAimCrouchAnim(bool standUp)
        {
            if (aim.angleAim > 0)
                PlayMidAnimationByHash(AnimatorHashes.Anim_StandAUCrouch, standUp);
            else if (aim.angleAim < 0)
                PlayMidAnimationByHash(AnimatorHashes.Anim_StandADCrouch, standUp);
        }
        private void HorizontalMovement()
        {
            if ((IsCrouched && !InTransition) || NextState == GroundState.Crouched)
            {
                anim.Play(anim.GetCurrentAnimatorStateInfo(0).fullPathHash, 0, .99f);
                NextState = GroundState.None;
                if (IsMorphballed)
                    HandleCrouchAnim(true, true);
                else
                    HandleCrouchAnim(true);
            }

            aim.StopAim();
            StopCoroutine(nameof(DecreaseSpeed));
            StopCoroutine(nameof(IncreaseSpeed));

            if (moonWalkActivated)
            {
                GroundState = GroundState.MoonWalk;
                if (LeftLook && xInput < 0) OnLeft(false);
                else if (!LeftLook && xInput > 0) OnLeft(true);
            }
            else
            {
                if (xInput < 0 && !LeftLook) OnLeft(true);
                else if (xInput > 0 && LeftLook) OnLeft(false);
            }

            shinespark.TrySetDirection(xInput, anim);
            if (xInput == 0)
                StartIncreaseSpeed();

            if (IsStanded && IsMoving && shinespark.SparkState == SparkSate.None)
                StopRun();


            if (shinespark.SparkState != SparkSate.Charged && IsCrouched && !groundOverHead)
                handCannon.InvokeOnStand();
        }
        public void OnVerticalStart(InputAction.CallbackContext context)
        {
            yInput = (int)context.ReadValue<float>();
            if (jumpController.Sticky)
                return;

            if (Time.timeScale > 0) StartedAction();
            else PlayerControllerInput.instance.AddToUnscaledActions(3, StartedAction);

            void StartedAction()
            {
                if (yInput > 0f) CheckAimUp();
                else if (yInput < 0f) CheckAimDown();
            }
        }
        public void OnVerticalCancel(InputAction.CallbackContext context)
        {
            if (InTransition)
                return;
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
            if (context.started && Time.timeScale > 0)
                DoMorph();
        }

        public void OnAngleAimUpStart(InputAction.CallbackContext context)
        {
            if (jumpController.Sticky && IsLanding)
                return;
            DoAngleAim(1);
        }
        public void OnAngleAimUpCancel(InputAction.CallbackContext context)
        {
            aim.AngleAimUpCanceled();
        }
        public void OnAngleAimDownStart(InputAction.CallbackContext context)
        {
            if (jumpController.Sticky && IsLanding)
                return;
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
                moonWalkActivated = true;
            }
        }
        public void OnInteract(InputAction.CallbackContext context)
        {
            Interactions?.Invoke();
        }
        public void OnMoonWalkCancel(InputAction.CallbackContext context)
        {
            moonWalkActivated = false;
            GroundState = GroundState.Stand;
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