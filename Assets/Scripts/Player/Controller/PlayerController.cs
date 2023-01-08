using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using MetroidDX.GameInput;
using MetroidDX.Player.Gun;
using MetroidDX.Player.Habilities;
using MetroidDX.Events;
using UnityEngine.InputSystem.Interactions;
using MetroidDX.Game.UI;

namespace MetroidDX.Player
{
    public class PlayerController : MonoBehaviour
    {
        #region Properties
        [Header("References")]
        [SerializeField] Shinespark shinespark;
        [SerializeField] PlayerRunning playerRunning;
        [SerializeField] JumpController jumpController;
        [SerializeField] HandCannon handCannon;
        [SerializeField] CapsuleCollider2D capsule;
        [SerializeField] Transform camHandle;
        [SerializeField] SpriteRenderer spriteRenderer;
        [Header("Floor config")]
        [SerializeField] GroundChecker groundChecker;
        [SerializeField] float delayInputZeroMultiplier, delayPrecision = .05f;
        private float yInput = 0, spriteCenter, xInput = 0;
        private float slow = 1;
        private Animator anim;
        public GroundState groundState { get; set; } = GroundState.Stand;
        public Status status { get; set; } = Status.Normal;
        public bool isMoving => xInput != 0;
        public bool onMorphball => groundState == GroundState.Morphball;
        public bool canStickyToWall => onMorphball && canStick && !groundChecker.isGrounded;
        private bool onStand => groundState == GroundState.Stand;
        private bool onMoonWalk => groundState == GroundState.MoonWalk && isMoving;
        private bool groundOverHead;
        public bool canStick { get; set; } = false;
        public bool leftLook { get; set; }
        int[] animHash = new int[1];
        public Rigidbody2D rb { get; private set; }
        private Aim aim;
        public Vector3 transformCenter
        {
            get
            {
                return
                jumpController.CurrentJump == JumpType.Spin
                ? transform.position
                : new Vector3(transform.position.x, transform.position.y + spriteCenter);
            }
        }
        #endregion
        #region Unity methods
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponentInChildren<Animator>();
            animHash = new int[anim.parameterCount];
            for (int i = 0; i < anim.parameterCount; i++)
                animHash[i] = Animator.StringToHash(anim.parameters[i].name);

            PlayerControllerInput.instance.EnableAndSetCallbacks(this);
            aim = new Aim(CheckAimUp);
        }
        private void OnEnable()
        {
            PlayerEvents.current.onSlow += ApplySlow;
            PlayerEvents.current.onResetController += ResetState;
            PlayerEvents.current.onDownflash += CheckDownKey;
        }
        private void OnDisable()
        {
            PlayerEvents.current.onSlow -= ApplySlow;
            PlayerEvents.current.onResetController -= ResetState;
            PlayerEvents.current.onDownflash -= CheckDownKey;
        }
        void Update()
        {
            if (Time.timeScale > 0)
                FrameActions();
        }

        void FixedUpdate()
        {
            if (status != Status.Damaged && Time.timeScale > 0)
                CalculatePhysics();
        }
        void LateUpdate()
        {
            if (Time.timeScale > 0)
                AnimStates();
        }

        #endregion
        private bool CheckDownKey() => yInput < 0;
        public void RecoverSpeed()
        {
            slow = 1;
        }
        public void ApplySlow(bool applySlow)
        {
            if (applySlow)
                slow = .65f;
            else
                slow = 1;
        }
        private void CapsulePosition()
        {
            float y = spriteRenderer.bounds.size.y;
            spriteCenter = y / 2;
            float yDiff = y - (y - .026f);


            capsule.offset = new Vector2(0, .046f);
            capsule.size = new Vector2(.075f, y - .026f);

            if (jumpController.jumpType == JumpType.Spin)
                capsule.transform.localPosition = new Vector3(0, 0);
            else
                capsule.transform.localPosition = new Vector3(0, spriteCenter - yDiff);
        }
        private void FrameActions()
        {
            camHandle.position = transformCenter;
            groundOverHead = groundChecker.groundOverHead;

            CapsulePosition();

            if (status != Status.Damaged && groundState != GroundState.Event && Time.timeScale > 0)
            {
                groundChecker.SetFloorChecking(xInput, slow, FirstOnGround);

                if (groundState == GroundState.MoonWalk)
                {
                    if (leftLook && xInput < 0) OnLeft(false);
                    else if (!leftLook && xInput > 0) OnLeft(true);
                }

                if (groundChecker.isGrounded)
                    OnGround();
                else
                    jumpController.OnAir(spriteCenter, isMoving, groundState);

                jumpController.xInput = xInput;
            }
        }
        private void CalculatePhysics()
        {
            float xVelocity = onMoonWalk ?
            playerRunning.MoonWalkVelocity(xInput, slow)
            :
            playerRunning.RunningVelocity(xInput, slow);

            if (groundChecker.isGrounded && groundState != GroundState.Land)
                groundChecker.OnGroundSpeed(xInput, xVelocity);
            else
            if (!groundChecker.isGrounded && groundState != GroundState.Land)
                jumpController.AirMovement(xVelocity * .80f, slow);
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
            groundChecker.WallAndSlopeCheck(xInput);
            playerRunning.Run(xInput, slow);
        }
        internal void FirstOnGround(float y)
        {
            if (!onMorphball && !isMoving && aim.isAiming)
            {
                groundState = GroundState.Stand;
                rb.velocity = Vector2.zero;

                if (isMoving)
                    StartedHorizontal();
            }

            aim.StopAimDown();

            if (jumpController.jumpType != JumpType.Default &&
            jumpController.jumpType != JumpType.None)
            {
                StartCoroutine(FixPivot(y));
                if (groundOverHead)
                    handCannon.OnStand?.Invoke();

            }
            jumpController.FirstOnGround();
        }
        /// <summary>
        /// Fix the transform.position pivot center when player arrives to the ground at spin jump.
        /// </summary>
        /// <param name="y">point.y of the raycast collision with the ground</param>
        /// <returns></returns>
        IEnumerator FixPivot(float y)
        {
            yield return new WaitWhile(() =>
                anim.GetBool(animHash[6]) ||
                anim.GetBool(animHash[8]) ||
                anim.GetBool(animHash[10])
            );
            rb.position = new Vector3(transform.position.x, y, 0);
        }

        #endregion
        public void JumpAnimStates()
        {
            jumpController.AnimStates(animHash);
        }
        private void AnimStates()
        {
            bool isRunning = groundChecker.isGrounded && isMoving && !groundChecker.wallInFront && groundState != GroundState.Land;
            bool isIdle = groundChecker.isGrounded && (!isMoving || groundChecker.wallInFront) && groundState != GroundState.Land;

            anim.SetBool(animHash[0], onMorphball);
            anim.SetBool(animHash[1], isRunning && groundState != GroundState.MoonWalk); //walk
            anim.SetBool(animHash[2], handCannon.fireType != ShootMode.None && isRunning); //run aiming
            anim.SetBool(animHash[3], groundState == GroundState.Crouched);
            anim.SetBool(animHash[4], isIdle); //idle
            anim.SetBool(animHash[5], groundChecker.isGrounded);
            anim.SetBool(animHash[11], groundState == GroundState.Event); // save or gravity picked up
            anim.SetBool(animHash[12], onMoonWalk);
            anim.SetBool(animHash[13], groundState == GroundState.Stand && isIdle); // stand
            anim.SetFloat(animHash[16], slow);
            anim.SetFloat(animHash[18], rb.velocity.y);

            jumpController.AnimStates(animHash);
            aim.AnimStates(anim, animHash);
        }
        #region Public methods

        private void OnShinesparkFull()
        {
            rb.gravityScale = 0;
            status = Status.Powered;
            anim.Rebind();
            this.enabled = false;
        }
        private void OnShinesparkNone()
        {
            ResetState();
            if (status != Status.Damaged)
                status = Status.Normal;

            groundChecker.checkFloor = true;
        }
        public void SetDamageState(Vector2 knockBackForce)
        {
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.SetFire(false);
            status = Status.Damaged;
            rb.velocity = Vector2.zero;
            if (!onMorphball)
                anim.SetTrigger("Hitted");

            if (!groundOverHead)
                rb.AddForce(knockBackForce);

            Invoke(nameof(RestoreValuesAfterHit), .25f);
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
            groundChecker.FirstAir(false, spriteCenter);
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
            anim.SetFloat("AnimSpeed", 1);
        }
        public void SetTransformCenter(Vector3 vector) => transform.position = vector;
        public void RestoreValuesAfterHit()
        {
            status = Status.Normal;
            if (groundOverHead && !onMorphball)
                handCannon.OnStand?.Invoke();

            PlayerControllerInput.instance.Enable();
            handCannon.TryResetBeforePlayerHurt();
            groundChecker.checkFloor = enabled = true;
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
            if (groundState != GroundState.Land)
            {
                groundState = GroundState.Morphball;
                aim.ResetAim();
                anim.SetTrigger("DoMorph");
            }
        }
        #region Aim methods

        private void AimUpWhenCrouch()
        {
            if (!groundOverHead)
            {
                groundState = GroundState.StandUp;
                handCannon.OnStand?.Invoke();
            }
        }
        private void AimUpAtMorph()
        {
            if (!groundOverHead)
            {
                xInput = 0;
                aim.DoAimUp();
                groundState = GroundState.Unmorph;
                rb.velocity = Vector2.zero;
                handCannon.OnStand?.Invoke();
            }
        }
        private void AimUpWhenOnAir()
        {
            if (!groundOverHead)
            {
                handCannon.OnStand?.Invoke();
                aim.DoAimUp();
            }
        }
        private void CheckAimDown()
        {
            if (!groundChecker.isGrounded)
            {
                if (!onMorphball)
                    aim.DoAimDown();
            }
            else
            {
                switch (groundState)
                {
                    case GroundState.Stand:
                        if (!isMoving)
                        {
                            groundState = GroundState.Crouched;
                            handCannon.OnStand?.Invoke();
                        }
                        if (playerRunning.onSpeedBooster)
                            CrouchOnSpeedBooster();

                        break;
                    case GroundState.Crouched:
                        DoMorph();
                        break;
                }
            }
        }

        private void CheckAimUp()
        {
            if (groundChecker.isGrounded)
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
            }
            else
            {
                shinespark.TryUpShineSpark(anim);

                if (onStand)
                    AimUpWhenOnAir();
            }
        }

        private void DoAngleAimUp()
        {
            if (onMorphball)
                AimUpAtMorph();

            bool angleAimUp = aim.DoAngleAimUp();
            if (angleAimUp) shinespark.TryAngleShineSpark(leftLook, anim);
        }
        private void DoAngleAimDown()
        {
            if (onMorphball)
                AimUpAtMorph();

            aim.DoAngleAimDown();
        }
        private void CrouchOnSpeedBooster()
        {
            anim.Rebind();
            CancelHorizontalDelayed();
            xInput = 0;
            StopCoroutine(nameof(DelayCanceledHozizontal));
            groundState = GroundState.Crouched;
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
            if (context.started && groundState != GroundState.MoonWalk)
            {
                StopCoroutine(nameof(DelayMove));
                if (Time.timeScale > 0) StartedHorizontal();
                else PlayerControllerInput.instance.AddToUnscaledActions(2, StartedHorizontal);
            }
        }
        public void OnHorizontalCancel(InputAction.CallbackContext context)
        {
            xInput = (int)context.ReadValue<float>();
            if (context.canceled && groundState != GroundState.MoonWalk)
            {
                if (Time.timeScale > 0) CancelHorizontalDelayed();
                else PlayerControllerInput.instance.AddToUnscaledActions(0, CancelHorizontalDelayed);
            }
        }
        void CancelHorizontalDelayed()
        {
            aim.HorizontalCanceled();

            //fixs a bug when player unmorph while moving on ground and 
            //still pressing horizontal
            if (groundState == GroundState.Crouched)
                return;

            DelayCanceledHozizontal();
        }

        private void DelayCanceledHozizontal()
        {
            StopCoroutine(nameof(DelayMove));
            StartCoroutine(nameof(DelayMove), playerRunning.runningState);
        }
        IEnumerator DelayMove(RunningState prev)
        {
            xInput = leftLook ? -1 : 1;

            while (true)
            {
                if (groundState == GroundState.Crouched && prev == RunningState.Running
                    && !playerRunning.isMaxSpeedDefault)
                    shinespark.SparkState = SparkSate.Charged;
                if (leftLook)
                    xInput += Time.deltaTime * delayInputZeroMultiplier;
                else
                    xInput -= Time.deltaTime * delayInputZeroMultiplier;

                if ((xInput >= -delayPrecision && leftLook) || (xInput <= delayPrecision && !leftLook))
                    break;

                yield return null;
            }
            xInput = 0;
        }
        void StartedHorizontal()
        {
            aim.StopAim();

            //fix a bug
            if (groundState == GroundState.Unmorph)
            {
                PlayerControllerInput.instance.SetActiveJump(true);
                groundState = GroundState.Stand;
            }

            if (onStand && isMoving && shinespark.SparkState == SparkSate.None)
                playerRunning.StopRunWhenChangingDirections();

            if (groundState == GroundState.Crouched)
                groundState = GroundState.Stand;

            if (xInput < 0 && !leftLook) OnLeft(true);
            else if (xInput > 0 && leftLook) OnLeft(false);

            if (shinespark.SparkState != SparkSate.Charged)
            {
                if (groundState == GroundState.Crouched && !groundOverHead)
                    handCannon.OnStand?.Invoke();
            }

            shinespark.TrySetDirection(xInput, anim);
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
        public void OnRun(InputAction.CallbackContext context)
        {
            if (!groundChecker.isGrounded) return;

            if (context.started)
            {
                if (onStand && isMoving && playerRunning.runningState == RunningState.Default)
                    playerRunning.runningState = RunningState.Running;
                else if (onStand && isMoving && playerRunning.runningState == RunningState.Running)
                    playerRunning.StopRun();
            }
        }
        public void OnJumpStart(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (groundState != GroundState.Crouched)
                {
                    aim.ResetAim();
                    jumpController.Jump(spriteCenter, onMorphball, canStickyToWall);
                }
                if (onMoonWalk)
                {
                    groundState = GroundState.Stand;
                    StartedHorizontal();
                }
            }
        }
        public void OnJumpCancel(InputAction.CallbackContext context)
        {
            if (context.canceled && groundState != GroundState.Crouched)
                jumpController.StopJump();
        }

        public void OnAngleAimUpStart(InputAction.CallbackContext context)
        {
            if (context.started && !jumpController.sticky)
                DoAngleAimUp();
        }
        public void OnAngleAimUpCancel(InputAction.CallbackContext context)
        {
            if (context.canceled)
                aim.AngleAimUpCanceled();
        }
        public void OnAngleAimDownStart(InputAction.CallbackContext context)
        {
            if (context.started && !jumpController.sticky)
                DoAngleAimDown();
        }
        public void OnAngleAimDownCancel(InputAction.CallbackContext context)
        {
            if (context.canceled)
                aim.AngleAimDownCanceled();
        }

        public void OnMoonWalkStart(InputAction.CallbackContext context)
        {
            if (context.started && context.interaction is HoldInteraction)
            {
                if (groundState == GroundState.Stand && !isMoving && groundChecker.isGrounded && aim.aimUpDown == 0)
                    groundState = GroundState.MoonWalk;
            }
        }
        public void OnMoonWalkCancel(InputAction.CallbackContext context)
        {
            if (context.canceled)
            {
                groundState = GroundState.Stand;
                StartedHorizontal();
            }
        }
    }
    public enum Status
    {
        Normal = 0, Powered = 1, Damaged = 2
    }
    public enum GroundState
    {
        Crouched, Morphball, Stand, Land, Event, StandUp, Unmorph, MoonWalk
    }
}