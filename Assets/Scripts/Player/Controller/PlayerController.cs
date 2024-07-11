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
        [Header("Running and Speed Booster config")]
        [SerializeField] float regularSpeed = 88f;
        [Tooltip("Standard running without any boost.")]
        [SerializeField] float runningSpeed = 100;
        [Tooltip("Speed Booster max speed")]
        [SerializeField] float speedBooster = 140;
        [SerializeField] float maxSpeed;
        [SerializeField] float timeForRunning = 1.3f;
        [SerializeField] float timeForStopRunning = .25f;
        [Header("References")]
        [SerializeField] AudioSource effectsSource;
        [SerializeField] GameObject ghostPrefab;
        [SerializeField] JumpController jumpController;
        [SerializeField] Shinespark shinespark;
        [SerializeField] HandCannon handCannon;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] GroundChecker groundChecker;
        private float currentSpeed;
        private int lastXInput;
        private RunningState runningState = RunningState.Default;
        private bool IsRunning => runningState == RunningState.Running;
        public bool IsSpeedBooster => runningState == RunningState.SpeedBooster;
        private float yInput = 0, xInput = 0;
        private float slow = 1;
        private bool isGrounded = true;
        private Animator anim;
        public GroundState GroundState { get; set; } = GroundState.Stand;
        private GroundState NextState = GroundState.None;
        public Status Status { get; set; } = Status.Normal;
        public bool IsMoving => xInput != 0;
        public bool IsCrouched => GroundState == GroundState.Crouched;
        public bool IsMorphballed => GroundState == GroundState.Morphball;
        public bool IsStanUp => GroundState == GroundState.Stand;
        public bool IsLanding => GroundState == GroundState.Land;
        private bool InTransition => NextState != GroundState.None;
        private bool IsMoonwalking => GroundState == GroundState.MoonWalk && IsMoving;
        public bool CanStickToWall => IsMorphballed && CanStick && !isGrounded;
        private bool hasGroundAbove, moonWalkActivated, hasWallInFront;
        public bool CanStick { get; set; } = false;
        public bool LeftLook => transform.eulerAngles.y != 0;
        Ghost ghost;
        public Rigidbody2D Rigid { get; set; }
        public Action Interactions { get; set; }
        Coroutine speedIncrement, speedDecrement;
        private Aim aim;
        private float moonwalkSpeedDecreaser = 1;
        public float CurrentGravityForce { get; set; } = 1;
        public Vector3 TransformCenter => new(transform.position.x, transform.position.y + spriteRenderer.bounds.extents.y);
        #endregion
        #region Unity methods
        void Start()
        {
            Rigid = GetComponent<Rigidbody2D>();
            anim = GetComponentInChildren<Animator>();
            maxSpeed = regularSpeed;

            aim = new Aim(CheckAimUp);
            InitGhost();
        }
        private void OnEnable()
        {
            PlayerEvents.current.OnDownflash += CheckDownKey;
        }
        private void OnDisable()
        {
            PlayerEvents.current.OnDownflash -= CheckDownKey;
        }
        private void OnDestroy()
        {
            Destroy(ghost.gameObject);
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
            if (Time.timeScale > 0)
                AnimStates();
        }

        #endregion
        private bool CheckDownKey() => yInput < 0;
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

        private void FrameActions()
        {
            hasGroundAbove = groundChecker.HasGroundOverHead();
            hasWallInFront = groundChecker.CheckWallInFront();

            if (!jumpController.IsJumping)
                isGrounded = groundChecker.CheckGround();
            else
                isGrounded = false;

            if (shinespark.SparkState != ShinesparkState.Spark && !isGrounded)
                jumpController.OnAir(hasGroundAbove);

            if (jumpController.IsSpinJumping || jumpController.IsDashing)
                UpdateGhost();
            else
                ghost.Disable();
        }
        void UpdateGhost()
        {
            if (!ghost.gameObject.activeSelf)
                ghost.UpdatePositionImmediately(spriteRenderer.sprite, false, transform);
            else
                ghost.UpdatePosition(spriteRenderer.sprite, false, transform);
        }
        private void CalculatePhysics()
        {
            float xVelocity = GetVelocity();
            if (isGrounded)
                Rigid.gravityScale = xVelocity == 0 ? 0 : CurrentGravityForce;
            else
                Rigid.gravityScale = CurrentGravityForce;

            if (hasWallInFront)
                Rigid.velocity = Vector2.up * Rigid.velocity.y;
            if (isGrounded && !IsLanding)
                Rigid.velocity = groundChecker.OnGroundMovement(xVelocity);
            else if (!isGrounded && !IsLanding)
                jumpController.UpdateVelocity(xVelocity);
        }
        public void CancelMoonWalkingOnJump()
        {
            if (IsMoonwalking)
                CancelMoonwalk();
        }
        void InitGhost()
        {
            ghost = Instantiate(ghostPrefab, transform.position, Quaternion.identity, null).GetComponent<Ghost>();
            ghost.Init(8);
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
        public void OnMorphPipelineIn()
        {
            ResetRigidVelocity();
            GetComponentInChildren<Collider2D>().enabled = false;
            Rigid.gravityScale = 0;
            groundChecker.Disable();
            enabled = false;
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
        }
        public void OnMorphPipelineOut()
        {
            groundChecker.Enable();
            enabled = true;
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
            Rigid.gravityScale = 1;
            GetComponentInChildren<Collider2D>().enabled = true;
        }
        public void OnSave(Vector2 position, float time = 3)
        {
            SetGroundStateSave(position);
            Invoke(nameof(StopAnimation), time);
        }
        public void OnWarpEnter(Vector2 position, bool isHorizontal, bool isLookingDown)
        {
            Rigid.Sleep();
            CurrentGravityForce = slow = 1;
            if (!isHorizontal && !isLookingDown)
            {
                position.y -= spriteRenderer.size.y / 2;
                SetTransformPosition(position);
            }
            else
            {
                SetTransformPosition(position);
            }
            enabled = false;
        }
        public void OnWarpExit()
        {
            if (shinespark.SparkState != ShinesparkState.Spark && !enabled)
                enabled = true;
            Rigid.WakeUp();
        }
        private void FrontIdle(Vector2 position)
        {
            jumpController.StopJump();
            jumpController.ResetState();
            ResetState();
            SetTransformPosition(position);
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
        }
        public void AfterShinespark()
        {
            // ResetState();
            GroundState = GroundState.Stand;
            anim.Rebind();
            AnimStates();
            RestoreValuesAfterHit();
        }
        public void StopAnimation()
        {
            GroundState = GroundState.Stand;
            Pause.current.Enable();
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
        }

        #region On ground methods
        public void OnGroundLand()
        {
            ResetRigidVelocity();
            if (IsMorphballed)
            {
                jumpController.OnLandGround();
                return;
            }

            if (Status == Status.Stun || Status == Status.Hurt)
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

            jumpController.OnLandGround();
        }
        #endregion
        private void AnimStates()
        {
            anim.SetBool(AnimatorHashes.Param_Morph, IsMorphballed);
            anim.SetBool(AnimatorHashes.Param_Crouch, IsCrouched);
            anim.SetBool(AnimatorHashes.Param_Idle, !IsMoving || (hasGroundAbove && isGrounded));
            anim.SetBool(AnimatorHashes.Param_IsGrounded, isGrounded);
            anim.SetBool(AnimatorHashes.Param_MoonWalk, IsMoonwalking);
            anim.SetBool(AnimatorHashes.Param_Stand, IsStanUp);
            anim.SetBool(AnimatorHashes.Param_Save, GroundState == GroundState.Save);

            anim.SetBool(AnimatorHashes.Param_Shoot, handCannon.PreparedToShoot || jumpController.IsAirShooting);

            anim.SetFloat(AnimatorHashes.Param_VelY, Rigid.velocity.y);

            jumpController.AnimStates(anim, aim.IsAiming, IsMorphballed);
            aim.AnimStates(anim, AnimatorHashes.Param_AngleAim, AnimatorHashes.Param_UpDown);
        }
        #region Public methods

        private void OnShinesparkFull()
        {
            Rigid.gravityScale = 0;
            Status = Status.Power;
            anim.Rebind();
            this.enabled = false;
        }
        private void OnShinesparkNone()
        {
            ResetState();
            Rigid.gravityScale = 1;
            if (Status != Status.Hurt)
                Status = Status.Normal;

        }

        public void SetDamageState(PlayerDamageInfo knockbackInfo)
        {
            PlayerControllerInput.instance.Disable();
            handCannon.DisableInputWhilePlayerHurt();
            Status = Status.Hurt;
            ResetRigidVelocity();
            currentSpeed = 0;
            CancelSpeedIncrement();
            CancelSpeedDecrement();

            bool lookToLeft = knockbackInfo.direction == 1;
            OnLeft(lookToLeft);

            if (!IsMorphballed)
            {
                GroundState = GroundState.Stand;
                anim.SetTrigger("Hitted");
            }
            if (IsMorphballed)
                GroundState = GroundState.Morphball;

            if (knockbackInfo.isStunned)
                Stun();
            else
                Invoke(nameof(RestoreValuesAfterHit), 0.33f);
        }
        public void SetDeathState()
        {
            PlayerControllerInput.instance.Disable();
            handCannon.DisableInputWhilePlayerHurt();

            Status = Status.Hurt;
            ResetRigidVelocity();
            currentSpeed = 0;
        }
        public void OnStickyToWall(bool enabled)
        {
            PlayerControllerInput.instance.SetActiveHorizontal(enabled);
            currentSpeed = 0;
            if (!enabled)
                xInput = 0;
        }
        public void AfterCrystalFlash()
        {
            ResetState();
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
            currentSpeed = xInput = yInput = 0;
            aim.ResetAim();
            ResetRigidVelocity();
            handCannon.FireMode = ShootMode.None;
            if (!IsMorphballed)
            {
                GroundState = GroundState.Stand;
                anim.Rebind();
            }

            AnimStates();
            anim.SetFloat(AnimatorHashes.Param_AnimSpeed, 1);
        }
        public void SetTransformPosition(Vector2 vector, bool ignoreSpriteAnchor = true)
        {
            transform.position = ignoreSpriteAnchor ? vector : vector - Vector2.up * spriteRenderer.bounds.extents.y;
        }

        public void RestoreValuesAfterHit()
        {
            Status = Status.Normal;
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
            ResetRigidVelocity();
            PlayAnimationByHash(AnimatorHashes.Anim_Stun);
            yield return new WaitForSeconds(2);
            bool hasGroundOverHead = groundChecker.HasGroundOverHead();
            if (hasGroundOverHead)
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
            Rigid.bodyType = RigidbodyType2D.Dynamic;
        }
        private void StopMovement()
        {
            currentSpeed = xInput = yInput = 0;
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            Rigid.bodyType = RigidbodyType2D.Static;
            this.enabled = false;
        }
        public void CatchByEnemy(bool c)
        {
            anim.Rebind();
            gameObject.GetChild(0).GetComponent<AudioSource>().mute = c;
            CapsuleCollider2D playerHurtbox = GetComponentInChildren<CapsuleCollider2D>();
            if (c)
            {
                anim.Play("Fall", 0, 1);
                StopMovement();
                playerHurtbox.isTrigger = true;
            }
            else
            {
                playerHurtbox.isTrigger = false;
                EnableMovement();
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
            SetTransformPosition(RuntimeData.instance.GetSpawnPosition());
            PlayAnimationByHash(AnimatorHashes.Anim_Quiet);
            Rigid.bodyType = RigidbodyType2D.Dynamic;
            PlayerControllerInput.instance.Enable();
        }
        public void StopRun()
        {
            StartSpeedDecrement(regularSpeed);
        }
        private void Stun() => StartCoroutine(nameof(WaitForLandOnGroundAfterHurt));

        private float GetVelocity() => lastXInput * (currentSpeed * moonwalkSpeedDecreaser) / slow;
        public void SetSpeedToDefault() => maxSpeed = runningSpeed;
        public void SetSpeedToBooster() => maxSpeed = speedBooster;
        public void RecoverSpeedBooster()
        {
            if (IsMoving)
            {
                currentSpeed = speedBooster;
                runningState = RunningState.Running;
            }
        }

        private void Run()
        {
            CancelSpeedIncrement();
            float targetSpeed = maxSpeed == speedBooster ? speedBooster : regularSpeed;
            StartSpeedIncrement(targetSpeed);
        }
        public void OnRun(InputAction.CallbackContext context)
        {
            if (IsStanUp && IsMoving && !IsRunning && isGrounded)
                Run();
        }
        public void OnRunCanceled(InputAction.CallbackContext context)
        {
            if (IsStanUp && IsRunning)
                StopRun();
        }

        #region Aim methods
        private void AimUpOnAir()
        {
            if (hasGroundAbove)
                return;

            if (!IsMorphballed)
            {
                aim.DoAimUp();
            }
            else
            {
                aim.DoAimUp();
                GroundState = GroundState.Stand;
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
                    }
                    if (IsSpeedBooster && !shinespark.IsCharged)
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
                        if (!hasGroundAbove)
                        {
                            HandleCrouchAnim(true);
                        }
                        break;
                    case GroundState.Morphball:
                        if (!hasGroundAbove)
                        {
                            HandleCrouchAnim(true);
                            if (!IsMoving)
                                CancelHorizontalDelayed();
                        }
                        break;
                }
                return;
            }

            shinespark.TryUpwardsShinespark(anim);

            AimUpOnAir();
        }

        private void DoAngleAim(int v)
        {
            if (IsMorphballed)
            {
                if (!hasGroundAbove)
                {
                    if (isGrounded)
                        CancelHorizontalDelayed();
                    HandleCrouchAnim(true);
                }

                if (v == 1) aim.DoAngleAimUp();
                else aim.DoAngleAimDown();
                return;
            }
            else if (v == 1)
            {
                bool angleAimUp = aim.DoAngleAimUp();
                if (angleAimUp) shinespark.TryAngleShinespark(LeftLook, anim);
            }
            else
            {
                aim.DoAngleAimDown();
            }

        }
        private void CrouchOnSpeedBooster()
        {
            shinespark.SparkState = ShinesparkState.Charged;
            currentSpeed = 0;
            CancelSpeedIncrement();
            HandleCrouchAnim(false);
        }
        #endregion
        public void OnLeft(bool value)
        {
            transform.eulerAngles = value ? transform.up * 180 : Vector2.zero;
        }
        #endregion
        public void OnHorizontalStart(InputAction.CallbackContext context)
        {
            int value = (int)context.ReadValue<float>();
            xInput = value;
            lastXInput = value;
            if (Time.timeScale > 0) HorizontalMovement();
            else PlayerControllerInput.instance.AddToUnscaledActions(2, HorizontalMovement);
        }
        public void OnHorizontalCancel(InputAction.CallbackContext context)
        {
            int value = (int)context.ReadValue<float>();
            xInput = value;
            lastXInput = value;
            if (Time.timeScale > 0) CancelHorizontalDelayed();
            else PlayerControllerInput.instance.AddToUnscaledActions(0, CancelHorizontalDelayed);
        }

        void CancelHorizontalDelayed()
        {
            CancelSpeedIncrement();
            StartSpeedDecrement(0);
            aim.HorizontalCanceled();
        }
        void CancelSpeedIncrement()
        {
            if (speedIncrement != null)
                StopCoroutine(speedIncrement);
        }
        void CancelSpeedDecrement()
        {
            if (speedDecrement != null)
                StopCoroutine(speedDecrement);
        }

        private IEnumerator IncreaseSpeed(float max)
        {
            float timeElapsed = 0f;
            if ((LeftLook && xInput > 0) || (!LeftLook && xInput < 0))
                yield return new WaitForSeconds(.05f);

            while (timeElapsed < timeForRunning)
            {
                currentSpeed = Mathf.Lerp(currentSpeed, max, timeElapsed / timeForRunning);
                SetRunningState(currentSpeed);
                yield return null;
                timeElapsed += Time.deltaTime;
            }
        }
        private IEnumerator DecreaseSpeed(float targetSpeed)
        {
            float timeElapsed = 0f;
            float current = this.currentSpeed;
            while (timeElapsed < timeForStopRunning && isGrounded)
            {
                currentSpeed = Mathf.Lerp(current, targetSpeed, timeElapsed / timeForStopRunning);
                SetRunningState(currentSpeed);
                yield return null;
                timeElapsed += Time.deltaTime;
            }
        }
        void SetRunningState(float speed)
        {
            if (speed <= regularSpeed)
            {
                runningState = RunningState.Default;
                shinespark.SpeedBoosterCancel();
            }
            if (speed > regularSpeed && speed < speedBooster)
            {
                runningState = RunningState.Running;
                shinespark.SpeedBoosterCancel();
            }
            else if (speed >= speedBooster)
            {
                runningState = RunningState.SpeedBooster;
                shinespark.SparkState = ShinesparkState.SpeedBooster;
            }
        }
        IEnumerator WaitForUnmorphToStanup()
        {
            CancelSpeedIncrement();
            StartSpeedDecrement(0);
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
                        CancelSpeedIncrement();
                        currentSpeed = 0;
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
        void ResetRigidVelocity() => Rigid.velocity = Vector2.zero;
        private void AngleAimCrouchAnim(bool standUp)
        {
            if (aim.angleAim > 0)
                PlayMidAnimationByHash(AnimatorHashes.Anim_StandAUCrouch, standUp);
            else if (aim.angleAim < 0)
                PlayMidAnimationByHash(AnimatorHashes.Anim_StandADCrouch, standUp);
        }
        void StartSpeedIncrement(float maxSpeed)
        {
            speedIncrement = StartCoroutine(nameof(IncreaseSpeed), maxSpeed);
        }
        void StartSpeedDecrement(float targetSpeed)
        {
            speedDecrement = StartCoroutine(nameof(DecreaseSpeed), targetSpeed);
        }
        private void HorizontalMovement()
        {
            if (IsCrouched && hasGroundAbove)
            {
                UpdateOrientation();
                return;
            }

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
            StartSpeedIncrement(regularSpeed);
            if (moonWalkActivated)
            {
                GroundState = GroundState.MoonWalk;
                if (LeftLook && xInput < 0) OnLeft(false);
                else if (!LeftLook && xInput > 0) OnLeft(true);
            }
            else
                UpdateOrientation();

            shinespark.TryHorizontalShinespark(xInput, anim);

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
                && IsStanUp && !IsMoving && isGrounded && aim.aimUpDown == 0)
            {
                moonWalkActivated = true;
                moonwalkSpeedDecreaser = .3f;
            }
        }
        public void OnInteract(InputAction.CallbackContext context)
        {
            Interactions?.Invoke();
        }
        public void OnMoonWalkCancel(InputAction.CallbackContext context)
        {
            CancelMoonwalk();
        }
        void CancelMoonwalk()
        {
            moonWalkActivated = false;
            moonwalkSpeedDecreaser = 1;
            GroundState = GroundState.Stand;
            UpdateOrientation();
        }
        void UpdateOrientation()
        {
            if (xInput < 0 && !LeftLook) OnLeft(true);
            else if (xInput > 0 && LeftLook) OnLeft(false);
        }
        public void ApplySlow(SlowData newSlow)
        {
            slow += newSlow.AppliedSlow;
            if (slow > 1)
            {
                effectsSource.pitch = .65f;
                anim.SetFloat(AnimatorHashes.Param_AnimSpeed, .65f);
            }
            switch (newSlow.slowType)
            {
                case SlowType.Enemy:
                    CurrentGravityForce += newSlow.AppliedSlow;
                    break;
                case SlowType.Liquid:
                    CurrentGravityForce -= newSlow.AppliedSlow;
                    break;
            }
        }

        public void RevokeSlow(SlowData newSlow)
        {
            slow -= newSlow.AppliedSlow;
            switch (newSlow.slowType)
            {
                case SlowType.Enemy:
                    CurrentGravityForce -= newSlow.AppliedSlow;
                    break;
                case SlowType.Liquid:
                    CurrentGravityForce += newSlow.AppliedSlow;
                    break;
            }
            if (slow <= 1)
            {
                anim.SetFloat(AnimatorHashes.Param_AnimSpeed, 1f);
                effectsSource.pitch = 1;
                slow = 1;
            }

        }
    }
    public enum RunningState
    {
        Default, Running, SpeedBooster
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