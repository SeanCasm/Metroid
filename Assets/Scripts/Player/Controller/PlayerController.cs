using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using MetroidDX.Events;
using UnityEngine.InputSystem.Interactions;
using System;
using MetroidDX.GameInput;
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
        [Header("References")]
        [SerializeField] Animator anim;
        [SerializeField] AudioSource effectsSource;
        [SerializeField] JumpController jumpController;
        [SerializeField] Shinespark shinespark;
        [SerializeField] HandCannon handCannon;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] GroundChecker groundChecker;
        [SerializeField] PlayerRunningController speedbooster;
        [SerializeField] MorphShield morphShield;
        [SerializeField] InputHandler inputHandler;
        [SerializeField] PlayerControllerInput controllerInput;
        private float currentSpeed, targetSpeed, maxSpeed;
        private float yInput = 0, xInput = 0, lastXInput;
        private float movementSlow = 1;
        private bool isGrounded = true;
        public GroundState GroundState { get; set; } = GroundState.Stand;
        private GroundState NextState = GroundState.None;
        public Status Status { get; set; } = Status.Normal;
        public bool IsMoving => xInput != 0 && currentSpeed != 0;
        public bool IsCrouched => GroundState == GroundState.Crouched;
        public bool IsMorphballed => GroundState == GroundState.Morphball;
        public bool IsStanUp => GroundState == GroundState.Stand;
        public bool IsLanding => GroundState == GroundState.Land;
        private bool InTransition => NextState != GroundState.None;
        private bool IsMoonwalking => GroundState == GroundState.MoonWalk && IsMoving;
        private bool hasGroundAbove, moonWalkActivated, hasWallInFront;
        public bool LeftLook => transform.eulerAngles.y != 0;
        public Rigidbody2D Rigid { get; set; }
        public Action Interactions { get; set; }
        private Aim aim;
        private float moonwalkSpeedDecreaser = 1;
        public float CurrentGravityForce { get; set; } = 1;
        public Vector3 TransformCenter => new(transform.position.x, transform.position.y + spriteRenderer.bounds.extents.y);
        public float FallingSpeedLimiter { get; set; }
        #endregion
        #region Unity methods
        void Start()
        {
            Rigid = GetComponent<Rigidbody2D>();
            maxSpeed = regularSpeed;

            aim = new Aim(CheckAimUp);
        }
        private void OnEnable()
        {
            PlayerEvents.current.OnKeyDown += CheckCrystalFlashConditions;
            PlayerEvents.current.OnPlayerDeathStart += OnDeath;
        }
        private void OnDisable()
        {
            PlayerEvents.current.OnKeyDown -= CheckCrystalFlashConditions;
            PlayerEvents.current.OnPlayerDeathStart -= OnDeath;
        }
        private void OnDestroy()
        {
            controllerInput.UnsubscribeInputActions();
        }

        void Update()
        {
            if (Time.timeScale > 0 && Status != Status.CrystalFlash)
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
        private bool CheckCrystalFlashConditions()
        {
            return yInput < 0 && isGrounded && !IsMoving;
        }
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
            hasGroundAbove = groundChecker.CheckGroundOverHead();
            hasWallInFront = groundChecker.CheckWallInFront();
            isGrounded = groundChecker.CheckGround(Rigid);

            if ((!isGrounded || hasWallInFront) && speedbooster.IsRunning)
                StopRun();

            if (IsMorphballed)
                handCannon.SwitchAmmunitionStack(true);
            else
                handCannon.SwitchAmmunitionStack(false);

            if (!IsCrouched)
            {
                if (currentSpeed < targetSpeed && xInput != 0)
                    currentSpeed += Time.deltaTime * 2 * movementSlow;
                else if (currentSpeed > targetSpeed && xInput == 0)
                    currentSpeed -= Time.deltaTime * 2;

                currentSpeed = Mathf.Clamp(currentSpeed, 0, targetSpeed);
                speedbooster.SetRunningState(currentSpeed, regularSpeed, speedBooster, movementSlow < 1, anim);
            }
            else
                currentSpeed = 0;

            if (shinespark.SparkState != ShinesparkState.Spark)
                jumpController.OnAir(hasGroundAbove, isGrounded);
        }
        private void CalculatePhysics()
        {
            float xVelocity = GetVelocity();
            if (isGrounded)
                Rigid.gravityScale = xVelocity == 0 ? 0 : CurrentGravityForce;
            else
                Rigid.gravityScale = CurrentGravityForce;

            if (hasWallInFront)
            {
                Rigid.velocity = Vector2.up * Rigid.velocity.y;
            }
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
        public void ElevatorExit()
        {
            inputHandler.EnableAll(true);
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
            inputHandler.EnablePlayerInputs(false);
        }
        public void OnMorphPipelineOut()
        {
            groundChecker.Enable();
            enabled = true;
            inputHandler.EnablePlayerInputs(true);
            Rigid.gravityScale = CurrentGravityForce;
            GetComponentInChildren<Collider2D>().enabled = true;
        }
        public void OnSave(Vector2 position, float time = 3)
        {
            effectsSource.Stop();
            jumpController.DisableGhost();
            anim.updateMode = AnimatorUpdateMode.UnscaledTime;
            SetGroundStateSave(position);
            StartCoroutine(StopSaveAnimation(time));
        }
        public void OnWarpEnter()
        {
            ResetRigidVelocity();
            inputHandler.EnablePause(false);
            inputHandler.EnableHandcannon(false);
            Rigid.bodyType = RigidbodyType2D.Static;
            CurrentGravityForce = movementSlow = 1;
            enabled = false;
        }
        public void OnWarpFadeCompleted(Vector2 position, bool isHorizontal, bool isLookingDown)
        {
            if (!isHorizontal && !isLookingDown)
            {
                position.y -= spriteRenderer.size.y / 2;
                SetTransformPosition(position);
            }
            else
            {
                SetTransformPosition(position);
            }
        }
        public void OnWarpExit()
        {
            if (shinespark.SparkState != ShinesparkState.Spark && !enabled)
                enabled = true;
            inputHandler.EnablePause(true);
            inputHandler.EnableHandcannon(true);
            Rigid.bodyType = RigidbodyType2D.Dynamic;
        }
        private void FrontIdle(Vector2 position)
        {
            jumpController.StopJump();
            jumpController.SetGround();
            ResetState();
            SetTransformPosition(position);
            inputHandler.EnablePlayerInputs(false);
        }
        public void AfterShinespark()
        {
            Status = Status.Normal;
            GroundState = GroundState.Stand;
            aim.ResetAim();
            ResetRigidVelocity();
            anim.Rebind();
            AnimStates();
            inputHandler.EnablePlayerControllerInput(true);
            handCannon.TryResetAfterPlayerHurt();
            StartCoroutine(InputListenerAfterShinespark());
        }
        IEnumerator InputListenerAfterShinespark()
        {
            float elapsed = 0;
            while (elapsed < 1)
            {
                Rigid.gravityScale = CurrentGravityForce / 3;
                float xVelocity = xInput * (regularSpeed / 2) * movementSlow;
                Rigid.velocity = new(xVelocity, Rigid.velocity.y);
                yield return null;
                elapsed += Time.fixedDeltaTime;
            }
            enabled = true;
        }
        IEnumerator StopSaveAnimation(float time)
        {
            yield return new WaitForSecondsRealtime(time);
            GroundState = GroundState.Stand;
            inputHandler.EnableAll(true);
            Time.timeScale = 1;
            anim.updateMode = AnimatorUpdateMode.Normal;
        }

        #region On ground methods
        public void OnGroundLand(Vector2 position)
        {
            var lastVelocity = ResetRigidVelocity();
            Rigid.MovePosition(position);

            if (IsMorphballed)
            {
                jumpController.LandOnGround();
                return;
            }

            if (Status == Status.Stun || Status == Status.Hurt)
                return;

            if (GroundState == GroundState.Save)
                return;

            if (lastVelocity.y < -4f || !IsMoving)
            {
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
            }
            else
            {
                anim.Rebind();
                GroundState = GroundState.Stand;
            }

            jumpController.LandOnGround();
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
            anim.SetBool("Hitted", Status == Status.Hurt && !IsMorphballed);

            anim.SetBool(AnimatorHashes.Param_Shoot, handCannon.PreparedToShoot || jumpController.IsAirShooting);

            anim.SetFloat(AnimatorHashes.Param_VelY, Rigid.velocity.y);

            jumpController.AnimStates(anim, aim.IsAiming, IsMorphballed || NextState == GroundState.Morphball);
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
            Rigid.gravityScale = CurrentGravityForce;
            if (Status != Status.Hurt)
                Status = Status.Normal;

        }

        public void ApplyDamageState(PlayerDamageInfo knockbackInfo)
        {
            inputHandler.EnablePlayerControllerInput(false);
            handCannon.DisableInputWhilePlayerHurt();
            Status = Status.Hurt;
            ResetRigidVelocity();
            ResetCurrentSpeed();
            jumpController.OnPlayerHurt();

            bool lookToLeft = knockbackInfo.direction == 1;
            OnLeft(lookToLeft);

            if (!IsMorphballed)
            {
                GroundState = GroundState.Stand;
            }
            if (IsMorphballed)
                GroundState = GroundState.Morphball;
        }
        void OnDeath()
        {
            Destroy(this);
            Destroy(handCannon);
        }
        public void OnCrystalFlash()
        {
            inputHandler.EnablePlayerInputs(false);
            Status = Status.CrystalFlash;
            transform.position += Vector3.up * .2f;
        }
        public void AfterCrystalFlash()
        {
            Status = Status.Normal;
            inputHandler.EnablePlayerInputs(true);
            if (hasGroundAbove)
                GroundState = GroundState.Morphball;

            if (isGrounded && hasGroundAbove)
                GroundState = GroundState.Crouched;
            else if (isGrounded && !hasGroundAbove)
                GroundState = GroundState.Stand;
        }
        public void ResetState()
        {
            StopAllCoroutines();
            ResetCurrentSpeed();
            xInput = yInput = 0;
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
            inputHandler.EnablePlayerControllerInput(true);
            handCannon.TryResetAfterPlayerHurt();
            enabled = true;
            Rigid.gravityScale = CurrentGravityForce;
        }
        private IEnumerator WaitForLandOnGroundAfterHurt()
        {
            Status = Status.Stun;
            ResetRigidVelocity();
            yield return new WaitUntil(() => isGrounded);
            jumpController.LandOnGround();
            PlayAnimationByHash(AnimatorHashes.Anim_Stun);
            yield return new WaitForSeconds(2);
            bool hasGroundOverHead = groundChecker.CheckGroundOverHead();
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
            inputHandler.EnablePlayerInputs(true);
            Rigid.bodyType = RigidbodyType2D.Dynamic;
        }
        private void StopMovement()
        {
            ResetCurrentSpeed();
            xInput = yInput = 0;
            inputHandler.EnablePlayerInputs(false);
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
            jumpController.MorphWhileJumping();
        }
        public void EnableAfterMainScene(bool newGame, float appearenceClipDuration)
        {
            groundChecker.enabled = false;
            GroundState = GroundState.Save;
            anim.SetBool(AnimatorHashes.Param_Save, true);
            string animation = newGame ? "Saved" : "Save";
            anim.Play(animation, 0, 0);
            Rigid.bodyType = RigidbodyType2D.Dynamic;
            StartCoroutine(StopSaveAnimation(appearenceClipDuration));
        }
        public void StopRun() => targetSpeed = IsMoving ? regularSpeed : 0;
        public void ApplyStun() => StartCoroutine(nameof(WaitForLandOnGroundAfterHurt));
        private float GetVelocity() => lastXInput * currentSpeed * moonwalkSpeedDecreaser * movementSlow;
        public void SetSpeedToDefault() => maxSpeed = runningSpeed;
        public void SetSpeedToBooster() => maxSpeed = speedBooster;
        private void Run()
        {
            targetSpeed = maxSpeed == speedBooster ? speedBooster : regularSpeed;
        }
        public void RecoverSpeedBooster()
        {
            if (IsMoving)
            {
                currentSpeed = speedBooster;
                speedbooster.StartRunning();
            }
        }

        public void OnRun(InputAction.CallbackContext context)
        {
            if (IsStanUp && IsMoving && !speedbooster.IsRunning && isGrounded)
                Run();
        }
        public void OnRunCanceled(InputAction.CallbackContext context)
        {
            if (IsStanUp && currentSpeed > regularSpeed)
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
                    if (speedbooster.IsSpeedBoosterActivated && !shinespark.IsCharged)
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
            ResetCurrentSpeed();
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
            targetSpeed = regularSpeed;
            speedbooster.ResetTimer();
            if (Time.timeScale > 0) HorizontalMovement();
            else controllerInput.AddToUnscaledActions(2, HorizontalMovement);
        }
        public void OnHorizontalCancel(InputAction.CallbackContext context)
        {
            int value = (int)context.ReadValue<float>();
            xInput = value;
            targetSpeed = 0;
            speedbooster.ResetTimer();
            if (Time.timeScale > 0) CancelHorizontalDelayed();
            else controllerInput.AddToUnscaledActions(0, CancelHorizontalDelayed);
        }

        void CancelHorizontalDelayed()
        {
            aim.HorizontalCanceled();
        }

        IEnumerator WaitForUnmorphToStanup()
        {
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
                        ResetCurrentSpeed();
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
        void ResetCurrentSpeed() => currentSpeed = 0;
        Vector2 ResetRigidVelocity()
        {
            Vector2 lastVelocity = Rigid.velocity;
            Rigid.velocity = Vector2.zero;
            return lastVelocity;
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
            if (morphShield.IsShieldActivated)
                return;

            if (Time.timeScale > 0) StartedAction();
            else controllerInput.AddToUnscaledActions(3, StartedAction);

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
            else controllerInput.AddToUnscaledActions(1, CanceledAction);

            void CanceledAction()
            {
                aim.CancelAim();
            }
        }
        public void OnMorphball(InputAction.CallbackContext context)
        {
            if (context.started && Time.timeScale > 0)
            {
                if (IsMorphballed)
                    morphShield.Switch();
                DoMorph();
            }
        }
        public void OnAngleAimUpStart(InputAction.CallbackContext context)
        {
            if (morphShield.IsShieldActivated || IsLanding)
                return;
            DoAngleAim(1);
        }
        public void OnAngleAimUpCancel(InputAction.CallbackContext context)
        {
            aim.AngleAimUpCanceled();
        }
        public void OnAngleAimDownStart(InputAction.CallbackContext context)
        {
            if (morphShield.IsShieldActivated || IsLanding)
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
            switch (newSlow.slowType)
            {
                case SlowType.Enemy:
                    movementSlow -= .3f;
                    break;
                case SlowType.Liquid:
                    movementSlow -= .5f;
                    ApplyRelantization();
                    break;
                case SlowType.Laser:
                    movementSlow -= .7f;
                    ApplyRelantization();
                    break;
            }
            if (movementSlow < .3f)
                movementSlow = .3f;
            void ApplyRelantization()
            {
                if (movementSlow < .8f)
                {
                    effectsSource.pitch = .9f;
                    anim.SetFloat(AnimatorHashes.Param_AnimSpeed, .65f);
                }
            }
        }

        public void RevokeSlow(SlowData newSlow)
        {
            switch (newSlow.slowType)
            {
                case SlowType.Enemy:
                    movementSlow += .3f;
                    break;
                case SlowType.Liquid:
                    movementSlow += .5f;
                    RevokeRelantization();
                    break;
                case SlowType.Laser:
                    movementSlow += .7f;
                    RevokeRelantization();
                    Status = Status.Normal;
                    break;
            }
            if (movementSlow > 1)
                movementSlow = 1;
            void RevokeRelantization()
            {
                if (movementSlow >= .8f)
                {
                    anim.SetFloat(AnimatorHashes.Param_AnimSpeed, 1f);
                    effectsSource.pitch = 1;
                    movementSlow = 1;
                }
            }
        }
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