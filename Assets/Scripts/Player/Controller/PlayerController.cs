using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System;
using UnityEngine.Events;
using MetroidDX.GameInput;
using MetroidDX.Player.Gun;
using MetroidDX.Player.PowerUps;

namespace MetroidDX.Player
{

    public class PlayerController : MonoBehaviour
    {
        #region Properties
        [SerializeField] CapsuleCollider2D capsule;
        [SerializeField] BoxCollider2D hurtBox;
        [SerializeField] Transform camHandle;
        [SerializeField] PlayerFXHandler playerFX;
        [Header("Floor config")]
        [SerializeField] GroundChecker groundChecker;
        [SerializeField] float spinOffset;
        [Header("Running and Speed Booster config")]
        [SerializeField, Range(0, 100)] float speed = 88f;
        [SerializeField] SpeedBooster speedBoosterComp;
        [SerializeField] Shinespark shinespark;
        [Tooltip("Standard running without any boost.")]
        [SerializeField, Range(0, 140)] float runningSpeed = 100;
        [Tooltip("Speed Booster max speed")]
        [SerializeField, Range(100, 200)] float speedBooster = 140;
        [SerializeField, Range(100, 200)] float maxSpeed;
        [SerializeField, Range(0.14f, 3)] float speedIncreaseOverTime = 1.5f;
        [Header("Misc events")]
        [SerializeField] UnityEvent onMorphball;
        private float yInput = 0, xVelocity, currentSpeed, angleAim;
        public float spriteCenter { get; private set; }
        public float xInput { get; set; } = 0;
        private Animator anim;
        private PlayerControllerBehaviour pBehaviour;
        private PlayerStatusBehaviour pStatus;
         private JumpController jumpController;
        private SpriteRenderer spriteRenderer;
        private HandCannon gun;
        private RunningState runningState = RunningState.None;
        public AngleAim aimState { get; private set; } = AngleAim.None;
        private int aimUpDown = 0;
        public float slow { get; set; } = 1;
        public float morphballSlow { get; set; } = 1;
        private bool groundOverHead;
        public bool canMorph { get; set; } = true;
        public bool leftLook { get; set; }
        int[] animatorHash = new int[27];

        public Rigidbody2D rb { get; private set; }
        #endregion
        #region Unity methods
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponentInChildren<Animator>();
            for (int i = 0; i < anim.parameterCount; i++) animatorHash[i] = Animator.StringToHash(anim.parameters[i].name);

            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

            gun = ControllerConnector.current.handCannon;
            pBehaviour = ControllerConnector.current.pCBehaviour;
            pStatus = ControllerConnector.current.playerStatusBehaviour;
            jumpController = ControllerConnector.current.jumpController;

            currentSpeed = speed;
        }

        void Update()
        {
            camHandle.position = TransformCenter();
            groundOverHead = groundChecker.GroundOverHead();
            if (!pStatus.isDamaged)
            {
                spriteCenter = spriteRenderer.bounds.size.y / 2;
                hurtBox.transform.position = capsule.bounds.center;
                hurtBox.size = new Vector2(capsule.bounds.size.x + .01f, capsule.bounds.size.y + .01f);

                groundChecker.SetFloorChecking();

                if (groundChecker.isGrounded)
                    OnGround();
                else
                {
                    jumpController.OnAir(spriteCenter, aimUpDown == 0, angleAim == 0);
                }
                jumpController.xInput = xInput;
            }
        }

        void FixedUpdate()
        {
            if (!pStatus.isDamaged)
            {
                if (groundOverHead && !pStatus.isMorphball)
                    xInput = 0;

                xVelocity = xInput * (currentSpeed * slow) * Time.deltaTime;

                if (!groundChecker.isGrounded)
                    jumpController.VelocityInAir(xVelocity, slow);

                groundChecker.FixedUpdateOnGround(xInput, xVelocity);
            }
        }
        void LateUpdate()
        {
            if (Time.timeScale > 0 && shinespark.ShinesparkState != ShinesparkState.Full) AnimStates();
        }

        #endregion
        public void SetAnimation(int index, bool enable) => anim.SetBool(animatorHash[index], enable);

        public Vector3 TransformCenter()
        {
            return jumpController.OnSpin ? transform.position : new Vector3(transform.position.x, transform.position.y + spriteCenter);
        }
        #region On ground methods
        void OnGround()
        {
            xInput = groundChecker.WallAndSlopeCheck(xInput);

            if (xInput != 0f)
            {
                if (runningState == RunningState.Running && slow == 1)
                {
                    currentSpeed += speedIncreaseOverTime;
                    if (currentSpeed >= maxSpeed) currentSpeed = maxSpeed;
                    if (currentSpeed >= speedBooster)
                    {
                        runningState = RunningState.MaxSpeed;
                        speedBoosterComp.InvokeGhost();
                    }
                }
                return;
            }

            if (runningState == RunningState.MaxSpeed && shinespark.ShinesparkState != ShinesparkState.Charged)
                speedBoosterComp.CancelGhost();

            rb.velocity = Vector2.zero;
            currentSpeed = speed;
        }
        internal void FirstOnGround(float y)
        {
            aimUpDown = 0;
            if (jumpController.isSpinJumping)
            {
                StartCoroutine(FixPivot(y));
                if (groundOverHead)
                    pStatus.Crouch();
            }

            jumpController.FirstOnGround();
            playerFX.StopAudio(StopAction.All);
        }
        /// <summary>
        /// Fix the transform.position pivot center when player arrives to the ground at spin jump.
        /// </summary>
        /// <param name="y">point.y of the raycast collision with the ground</param>
        /// <returns></returns>
        IEnumerator FixPivot(float y)
        {
            yield return new WaitWhile(() =>
                anim.GetBool(animatorHash[9]) ||
                anim.GetBool(animatorHash[12]) ||
                anim.GetBool(animatorHash[14])
            );
            transform.position = new Vector3(transform.position.x, y, 0);
        }

        #endregion
        public void SetVelocity(Vector2 velocity) => rb.velocity = velocity;
        #region On air methods 

        #endregion
        private void AnimStates()
        {
            anim.SetBool(animatorHash[0], angleAim < 0);
            anim.SetBool(animatorHash[1], angleAim > 0);
            anim.SetBool(animatorHash[2], pStatus.isMorphball);
            anim.SetBool(animatorHash[3], groundChecker.isGrounded && xInput != 0 && !groundChecker.wallInFront && !groundOverHead); //walk
            anim.SetBool(animatorHash[4], (groundChecker.ShootOnWalk || !gun.isNormalFire) && groundChecker.isGrounded && xInput != 0);
            anim.SetBool(animatorHash[5], pStatus.isCrouched);
            anim.SetBool(animatorHash[6], leftLook);
            anim.SetBool(animatorHash[7],/*idle*/groundChecker.isGrounded && xInput == 0);
            anim.SetBool(animatorHash[8], groundChecker.isGrounded);
            jumpController.AnimStates();

            anim.SetFloat("VerticalVelocity", rb.velocity.y);
            anim.SetFloat("AnimSpeed", slow > morphballSlow ? morphballSlow : slow);
            anim.SetInteger("upDown", aimUpDown);
            anim.SetInteger("leftRight", (int)xInput);
        }
        #region Delayed Methods
        void HyperJumpTimeAction()
        {
            runningState = RunningState.None;
            shinespark.ShinesparkState = ShinesparkState.None;
            speedBoosterComp.CancelGhost();
            if (shinespark.ShinesparkState != ShinesparkState.Full) speedBoosterComp.SetSpeedBooster(false);
        }
        #endregion
        #region Public methods
        public void OnShinesparkFull()
        {
            rb.gravityScale = 0;
            runningState = RunningState.None;
            pStatus.Powered();
            anim.Rebind();
            jumpController.OnShinesparkFull();
            this.enabled = false;
        }
        public void OnShinesparkNone()
        {
            if (!pStatus.isDamaged)
                pStatus.Normal();

            rb.gravityScale = groundChecker.isGrounded ? 8 : 1;
            this.enabled = groundChecker.checkFloor = true;
        }

        #region Rigidbody

        #endregion
        #region Animator
        #endregion
        public void SetSpeedToDefault() => maxSpeed = runningSpeed;
        public void SetSpeedToBooster() => maxSpeed = speedBooster;
        //Called in PlayerKnockBack UnityEvent
        public void SetDamageState()
        {
            ResetState();
            pStatus.Damaged();
            if (!pStatus.isMorphball)
                anim.SetTrigger("Hitted");
        }
        public void ResetState()
        {
            CancelInvoke();
            groundChecker.ResetState();
            PlayerControllerInput.instance.Disable();
            jumpController.ResetState();
            groundChecker.isGrounded = false;
            xInput = yInput = 0;
            angleAim = 0;
            aimUpDown = 0;
            HyperJumpTimeAction();
            gun.fireType = FireType.Normal;
            if (!pStatus.isMorphball)
                pStatus.Stand();

            runningState = RunningState.None;
            shinespark.ShinesparkState = ShinesparkState.None;
            anim.Rebind();
            AnimStates();
            anim.SetFloat("AnimSpeed", 1);
        }
        public void SetConstraints(RigidbodyConstraints2D constraints) => rb.constraints = constraints;
        public void SetTransformCenter(Vector3 vector) => transform.position = vector;
        public void RestoreValuesAfterHit()
        {
            pStatus.Normal();
            if (groundOverHead && !pStatus.isMorphball) pStatus.Crouch();
            if (!PlayerControllerInput.instance.lockFireInput) PlayerControllerInput.instance.Enable();
            groundChecker.checkFloor = enabled = true;
        }
        public void Freeze(bool freeze)
        {
            if (freeze)
            {
                xInput = yInput = 0;
                PlayerControllerInput.instance.Disable();
                SetConstraints(RigidbodyConstraints2D.FreezeAll);
                anim.enabled = this.enabled = false;
            }
            else
            {
                anim.enabled = this.enabled = true;
                PlayerControllerInput.instance.Enable();
                SetConstraints(RigidbodyConstraints2D.FreezeRotation);
            }
        }

        #region Aim methods
        public void AngleAimUpCanceled(InputAction.CallbackContext context)
        {
            switch (aimState)
            {
                case AngleAim.Both:
                    aimState = AngleAim.Down;
                    angleAim = -1;
                    break;
                case AngleAim.Up:
                    aimState = AngleAim.None;
                    angleAim = 0;
                    break;
            }
            aimUpDown = 0;
        }
        public void AngleAimUp(InputAction.CallbackContext context)
        {
            if (aimState != AngleAim.Down) AimUp();
            else
            {
                aimState = AngleAim.Both;
                angleAim = 0;
                aimUpDown = 1;
                CheckAimUp();
            }
            groundChecker.ShootOnWalk = false;
        }
        public void AngleAimDownCanceled(InputAction.CallbackContext context)
        {
            switch (aimState)
            {
                case AngleAim.Both:
                    aimState = AngleAim.Up;
                    angleAim = 1;
                    break;
                case AngleAim.Down:
                    aimState = AngleAim.None;
                    angleAim = 0;
                    break;
            }
            aimUpDown = 0;
        }
        public void AngleAimDown(InputAction.CallbackContext context)
        {
            if (aimState != AngleAim.Up) AimDown();
            else
            {
                aimState = AngleAim.Both;
                angleAim = 0;
                aimUpDown = 1;
                CheckAimUp();
            }
            groundChecker.ShootOnWalk = false;
        }
        private void CheckAimUp()
        {
            if (groundChecker.isGrounded)
            {
                pStatus.DoGroundState(
                    () => { if (xInput == 0 && angleAim == 0) aimUpDown = 1; },
                    () => { if (!groundOverHead && aimState != AngleAim.Both) pStatus.Stand(); },
                    () => { if (!groundOverHead) pStatus.Crouch(); }
                );

                return;
            }
            pStatus.DoGroundState(
                () => { if (angleAim == 0) aimUpDown = 1; },
                () =>
                {
                    if (!groundOverHead)
                    {
                        pStatus.Stand();
                        aimUpDown = 1;
                        jumpController.OnSpin = false;
                    }
                },
                () => { }
            );
        }
        private void OnMorphBall()
        {
            onMorphball?.Invoke();
            angleAim = 0;
            aimUpDown = 0;
        }
        private void AimUp()
        {
            angleAim = 1;
            aimState = AngleAim.Up;
            aimUpDown = 0;
            if (shinespark.ShinesparkState == ShinesparkState.Prepared)
            {
                shinespark.SetJumpAngleUp(leftLook);
                anim.SetTrigger("HyperJump LR");
            }
        }
        private void AimDown()
        {
            aimState = AngleAim.Down;
            angleAim = -1;
            aimUpDown = 0;
        }
        public void OnLeft(bool value)
        {
            leftLook = value;
            transform.eulerAngles = value ? new Vector2(0, 180) : new Vector2(0, 0);
        }
        #endregion

        public void MoveHorStartedAction()
        {
            aimUpDown = 0;

            if (xInput < 0 && !leftLook) OnLeft(true);
            else if (xInput > 0 && leftLook) OnLeft(false);
            if (shinespark.ShinesparkState != ShinesparkState.Prepared)
            {
                if (pStatus.isCrouched && !groundOverHead) pStatus.Stand();
            }
            else
            {
                shinespark.SetJumpToDirection(new Vector2(xInput, 0));
                anim.SetTrigger("HyperJump LR");
                CancelInvoke("HyperJumpTimeAction");
            }
        }
        public void MoveHorCanceledAction()
        {
            if (angleAim > 0) AimUp();
            else if (angleAim < 0) AimDown();

            if (groundChecker.isGrounded && speedBoosterComp.isInvoking)
                speedBoosterComp.CancelGhost();
            groundChecker.ShootOnWalk = false;
        }
        public void MoveVerStartedAction()
        {
            if (shinespark.ShinesparkState != ShinesparkState.Prepared)
            {
                if (yInput > 0f) CheckAimUp();
                else if (yInput < 0f)
                {
                    if (runningState == RunningState.MaxSpeed && groundChecker.isGrounded && !IsInvoking("HyperJumpTimeAction"))
                    {
                        shinespark.ShinesparkState = ShinesparkState.Charged;
                        speedBoosterComp?.SetSpeedBooster(true);
                        Invoke("HyperJumpTimeAction", 2f);
                    }
                    if (!pStatus.isMorphball && xInput == 0f && aimState == AngleAim.None && !groundChecker.isGrounded) { aimUpDown = -1; angleAim = 0; }
                    else if (canMorph && pStatus.isCrouched)
                        pStatus.Morph(OnMorphBall);
                    else if (pStatus.isStand && groundChecker.isGrounded && xInput == 0)
                        pStatus.Crouch();
                }
            }
            else
            {
                if (yInput > 0)
                {
                    CancelInvoke("HyperJumpTimeAction");
                    shinespark.SetJumpUp();
                    anim.SetTrigger("HyperJump up");
                    jumpController.onJumpingState = false;
                }
            }
        }
        public void MoveVerCanceledAction()
        {
            if (aimState == AngleAim.None && aimUpDown > 0) aimUpDown = 0;
        }
        public void MoveHorStarted(InputAction.CallbackContext context)
        {
            xInput = context.ReadValue<float>() > 0 ? 1 : -1;
            if (Time.deltaTime > 0) MoveHorStartedAction();
            else PlayerControllerInput.instance.AddToUnscaledActions(2, MoveHorStartedAction);
        }
        public void MoveHorCanceled(InputAction.CallbackContext context)
        {
            xInput = context.ReadValue<float>();
            if (Time.deltaTime > 0) MoveHorCanceledAction();
            else PlayerControllerInput.instance.AddToUnscaledActions(0, MoveHorCanceledAction);
        }
        public void MoveVerStarted(InputAction.CallbackContext context)
        {
            yInput = context.ReadValue<float>();
            if (Time.deltaTime > 0) MoveVerStartedAction();
            else PlayerControllerInput.instance.AddToUnscaledActions(3, MoveVerStartedAction);
        }
        public void MoveVerCanceled(InputAction.CallbackContext context)
        {
            yInput = context.ReadValue<float>();

            if (Time.deltaTime > 0) MoveVerCanceledAction();
            else PlayerControllerInput.instance.AddToUnscaledActions(1, MoveVerCanceledAction);
        }
        public void QuickMorphball(InputAction.CallbackContext context)
        {
            if (canMorph)
            {
                groundChecker.ShootOnWalk = false;
                pStatus.Morph(OnMorphBall);
            }
        }
        public void Run(InputAction.CallbackContext context)
        {
            if (groundChecker.isGrounded && !pStatus.isMorphball && xInput != 0)
                runningState = RunningState.Running;
        }
        public void RunCanceled(InputAction.CallbackContext context)
        {
            if (groundChecker.isGrounded && !pStatus.isMorphball) { currentSpeed = speed; runningState = RunningState.None; }
            if (groundChecker.isGrounded && speedBoosterComp.isInvoking) speedBoosterComp.CancelGhost();
        }

        #endregion
    }
}