using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using MetroidDX.GameInput;
using MetroidDX.Player.Gun;
using MetroidDX.Player.Habilities;
using static Metroid;

namespace MetroidDX.Player
{
    public class PlayerController : MonoBehaviour, IPlayerActions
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
        private float yInput = 0, spriteCenter, xInput = 0;
        public bool isMoving => xInput != 0;
        public float slow { get; set; } = 1;
        public float morphballSlow { get; set; } = 1;
        private Animator anim;
        private AngleAim aimState = AngleAim.None;
        public GroundState groundState { get; set; } = GroundState.Stand;
        public bool onMorphball => groundState == GroundState.Morphball;
        private bool onStand { get => groundState == GroundState.Stand; }
        public Status status { get; set; } = Status.Normal;
        private bool groundOverHead;
        public bool canMorph { get; set; } = true;
        public bool leftLook { get; set; }
        private int aimUpDown, angleAim;
        int[] animHash = new int[1];
        public Rigidbody2D rb { get; private set; }
        #endregion
        #region Unity methods
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.sharedMaterial.bounciness = 0;
            anim = GetComponentInChildren<Animator>();
            animHash = new int[anim.parameterCount];
            for (int i = 0; i < anim.parameterCount; i++)
                animHash[i] = Animator.StringToHash(anim.parameters[i].name);

            PlayerControllerInput.instance.EnableAndSetCallbacks(this);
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
        private void CapsulePosition()
        {
            spriteCenter = spriteRenderer.bounds.size.y / 2;

            if (groundState != GroundState.Morphball)
                capsule.size = new Vector2(.075f, spriteRenderer.bounds.size.y);
            else
                capsule.size = new Vector2(.075f, spriteRenderer.bounds.size.y - .01f);

            if (jumpController.jumpType == JumpType.Spin)
                capsule.transform.localPosition = new Vector3(0, 0);
            else
                capsule.transform.localPosition = new Vector3(0, spriteCenter);
        }
        private void FrameActions()
        {
            camHandle.position = TransformCenter();
            groundOverHead = groundChecker.GroundOverHead();

            CapsulePosition();

            if (status != Status.Damaged && groundState != GroundState.Event && Time.timeScale > 0)
            {
                groundChecker.SetFloorChecking(xInput);

                if (groundChecker.isGrounded)
                    OnGround();
                else
                    jumpController.OnAir(spriteCenter, xInput);

                jumpController.xInput = xInput;
            }
        }
        private void CalculatePhysics()
        {
            float xVelocity = groundState == GroundState.MoonWalk ?
            playerRunning.MoonWalkVelocity(xInput, slow)
            :
            playerRunning.RunningVelocity(xInput, slow);

            if (groundChecker.isGrounded && groundState != GroundState.Land)
                groundChecker.OnGroundSpeed(xInput, xVelocity);

            if (!groundChecker.isGrounded && groundState != GroundState.Land)
                jumpController.AirMovement(xVelocity, slow);
        }
        public void OnEvent(Vector2 position, float time)
        {
            OnStation();
            groundState = GroundState.Event;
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
            References.current.playerController.SetConstraints(RigidbodyConstraints2D.FreezeRotation);
            PauseInput.instance.Enable();
            GameMenuInput.instance.Enable();
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
        }
        public Vector3 TransformCenter()
        {
            return jumpController.CurrentJump == JumpType.Spin
            ? transform.position
            : new Vector3(transform.position.x, transform.position.y + spriteCenter);
        }
        #region On ground methods
        void OnGround()
        {
            groundChecker.WallAndSlopeCheck(xInput);
            playerRunning.Run(xInput, slow);
        }
        internal void FirstOnGround(float y)
        {
            if (groundState != GroundState.Morphball && !isMoving
            && aimState == AngleAim.None)
            {
                anim.SetTrigger("Land");
                groundState = GroundState.Land;
                StartCoroutine(nameof(StopLanding));
            }

            if (aimUpDown < 0)
                aimUpDown = 0;

            if (jumpController.jumpType != JumpType.Default &&
            jumpController.jumpType != JumpType.None)
            {
                StartCoroutine(FixPivot(y));
                if (groundOverHead)
                    handCannon.OnStand?.Invoke();

            }

            jumpController.FirstOnGround();
        }
        IEnumerator StopLanding()
        {
            float time = 0;
            while (time < .2f)
            {
                rb.velocity = Vector2.zero;
                time += Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }
            groundState = GroundState.Stand;

            if (isMoving)
                StartedHorizontal();
            else
                CanceledHorizontal();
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
            transform.position = new Vector3(transform.position.x, y, 0);
        }

        #endregion
        public void AddForce(Vector2 velocity) => rb.AddForce(velocity, ForceMode2D.Impulse);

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
            jumpController.AnimStates();
            anim.SetBool(animHash[11], groundState == GroundState.Event); // save or gravity picked up
            anim.SetBool(animHash[12], groundState == GroundState.MoonWalk && isMoving);
            anim.SetBool(animHash[13], groundState == GroundState.Stand && isIdle); // stand
            anim.SetInteger(animHash[15], angleAim);
            anim.SetFloat(animHash[16], slow > morphballSlow ? morphballSlow : slow);
            anim.SetInteger(animHash[17], aimUpDown);
            anim.SetFloat(animHash[18], rb.velocity.y);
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
            ResetState();
            if (groundState != GroundState.Morphball)
                anim.SetTrigger("Hitted");

            if (!groundOverHead)
                rb.AddForce(knockBackForce);

            Invoke(nameof(RestoreValuesAfterHit), .25f);
        }
        public void OnStation()
        {
            CancelInvoke();
            xInput = yInput = 0;
            aimUpDown = angleAim = 0;
            jumpController.ResetState();
            shinespark.AbortHyperJump();
            playerRunning.StopRun();
            handCannon.fireType = ShootMode.None;
            if (groundState != GroundState.Morphball)
            {
                handCannon.OnStand?.Invoke();
                groundState = GroundState.Stand;
                anim.Rebind();
            }
            AnimStates();
            anim.SetFloat("AnimSpeed", 1);
        }
        public void ResetState()
        {
            CancelInvoke();
            xInput = yInput = 0;
            aimUpDown = angleAim = 0;
            groundChecker.ResetState();
            jumpController.ResetState();
            shinespark.AbortHyperJump();
            playerRunning.StopRun();
            handCannon.fireType = ShootMode.None;
            if (groundState != GroundState.Morphball)
            {
                handCannon.OnStand?.Invoke();
                groundState = GroundState.Stand;
                anim.Rebind();
            }

            AnimStates();
            anim.SetFloat("AnimSpeed", 1);
        }
        public void SetConstraints(RigidbodyConstraints2D constraints) => rb.constraints = constraints;
        public void SetTransformCenter(Vector3 vector) => transform.position = vector;
        public void RestoreValuesAfterHit()
        {
            status = Status.Normal;
            if (groundOverHead && groundState != GroundState.Morphball)
                handCannon.OnStand?.Invoke();

            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.SetFire(true);
            groundChecker.checkFloor = enabled = true;
        }
        public void Freeze(bool freeze)
        {
            if (freeze)
            {
                xInput = yInput = 0;
                PlayerControllerInput.instance.Disable();
                HandCannonInput.instance.Disable();
                SetConstraints(RigidbodyConstraints2D.FreezeAll);
                anim.enabled = this.enabled = false;
            }
            else
            {
                anim.enabled = this.enabled = true;
                PlayerControllerInput.instance.Enable();
                HandCannonInput.instance.Enable();
                SetConstraints(RigidbodyConstraints2D.FreezeRotation);
            }
        }
        private void DoMorph()
        {
            if (canMorph && groundState != GroundState.Land)
            {
                groundState = GroundState.Morphball;
                aimUpDown = angleAim = 0;
                jumpController.CurrentJump = JumpType.None;
                anim.SetTrigger("DoMorph");
            }
        }
        #region Aim methods
        private void AngleAimUpCanceled()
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
        private void AngleAimUp()
        {
            if (aimState != AngleAim.Down)
                DoAngleAimUp();
            else
            {
                aimState = AngleAim.Both;
                angleAim = 0;
                aimUpDown = 1;
                CheckAimUp();
            }
        }
        private void AngleAimDownCanceled()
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
        }
        public void AngleAimDown()
        {
            if (aimState != AngleAim.Up)
                DoAngleAimDown();
            else
            {
                aimState = AngleAim.Both;
                angleAim = 0;
                aimUpDown = 1;
                CheckAimUp();
            }
        }
        private void AimUpWhenIdle()
        {
            if (!isMoving && angleAim == 0)
                aimUpDown = 1;
        }
        private void AimUpWhenCrouch()
        {
            if (!groundOverHead)
            {
                groundState = GroundState.StandUp;
                handCannon.OnStand?.Invoke();
            }
        }
        private void AimWhenMorph()
        {
            if (!groundOverHead)
            {
                aimUpDown = 1;
                groundState = GroundState.Unmorph;
                xInput = 0;
                rb.velocity = Vector2.zero;
                handCannon.OnStand?.Invoke();
            }
        }
        private void AimUpWhenOnAir()
        {
            if (!groundOverHead)
            {
                handCannon.OnStand?.Invoke();
                aimUpDown = 1;
                jumpController.CurrentJump = JumpType.None;
            }
        }
        private void CheckAimDown()
        {
            if (!groundChecker.isGrounded)
            {
                if (groundState != GroundState.Morphball && !isMoving && aimState == AngleAim.None)
                {
                    aimUpDown = -1;
                    angleAim = 0;
                }
                return;
            }
            switch (groundState)
            {
                case GroundState.Stand:
                    if (!isMoving)
                    {
                        groundState = GroundState.Crouched;
                        handCannon.OnStand?.Invoke();
                    }
                    break;
                case GroundState.Crouched:
                    DoMorph();
                    break;
            }
        }
        private void CheckAimUp()
        {
            if (groundChecker.isGrounded)
            {

                switch (groundState)
                {
                    case GroundState.Stand:
                        AimUpWhenIdle();
                        break;
                    case GroundState.Crouched:
                        AimUpWhenCrouch();
                        break;
                    case GroundState.Morphball:
                        AimWhenMorph();
                        break;
                }
            }
            else
            {
                if (shinespark.SparkState == SparkSate.Prepared)
                {
                    shinespark.SetJumpUp();
                    anim.SetTrigger("HyperJump up");
                    return;
                }

                if (onStand)
                    AimUpWhenOnAir();
            }
        }

        private void DoAngleAimUp()
        {
            aimUpDown = 0;
            if (onMorphball)
                AimWhenMorph();

            if (aimState == AngleAim.Down)
            {
                aimUpDown = 1;
                angleAim = 0;
                aimState = AngleAim.Both;
            }
            else
            {
                angleAim = 1;
                aimState = AngleAim.Up;
                if (shinespark.SparkState == SparkSate.Prepared)
                {
                    shinespark.SetJumpAngleUp(leftLook);
                    anim.SetTrigger("HyperJump LR");
                }
            }
        }
        private void DoAngleAimDown()
        {
            aimUpDown = 0;
            if (onMorphball)
                AimWhenMorph();
            if (aimState == AngleAim.Up)
            {
                aimUpDown = 1;
                angleAim = 0;
                aimState = AngleAim.Both;
            }
            else
            {
                aimState = AngleAim.Down;
                angleAim = -1;
            }
        }
        #endregion
        public void OnLeft(bool value)
        {
            leftLook = value;
            transform.eulerAngles = value ? new Vector2(0, 180) : new Vector2(0, 0);
        }
        #endregion
        public void OnHorizontal(InputAction.CallbackContext context)
        {
            xInput = context.ReadValue<float>();
            if (context.started && groundState != GroundState.MoonWalk)
            {
                if (Time.timeScale > 0) StartedHorizontal();
                else PlayerControllerInput.instance.AddToUnscaledActions(2, StartedHorizontal);
            }
            else if (context.canceled && groundState != GroundState.MoonWalk)
            {
                if (Time.timeScale > 0) CanceledHorizontal();
                else PlayerControllerInput.instance.AddToUnscaledActions(0, CanceledHorizontal);
            }
        }
        void CanceledHorizontal()
        {
            if (angleAim > 0) AngleAimUp();
            else if (angleAim < 0) AngleAimDown();

            if (!groundChecker.isGrounded)
                return;

            if (onStand)
                StartCoroutine("WaitShinespark", playerRunning.runningState);
            else
                playerRunning.StopRun();
        }
        void StartedHorizontal()
        {
            aimUpDown = 0;
            if (groundState == GroundState.Crouched)
                groundState = GroundState.Stand;

            if (xInput < 0 && !leftLook) OnLeft(true);
            else if (xInput > 0 && leftLook) OnLeft(false);

            if (shinespark.SparkState != SparkSate.Charged)
            {
                if (groundState == GroundState.Crouched && !groundOverHead)
                    handCannon.OnStand?.Invoke();
            }
            if (shinespark.SparkState == SparkSate.Prepared)
            {
                shinespark.SetJumpToDirection(new Vector2(xInput, 0));
                anim.SetTrigger("HyperJump LR");
            }
        }
        IEnumerator WaitShinespark(RunningState prev)
        {
            playerRunning.StopRun();
            yield return new WaitForSeconds(.1f);
            if (groundState == GroundState.Crouched && prev == RunningState.Running
            && !playerRunning.isMaxSpeedDefault)
                shinespark.SparkState = SparkSate.Charged;
        }
        public void OnVertical(InputAction.CallbackContext context)
        {
            yInput = context.ReadValue<float>();
            if (context.started)
            {
                if (Time.timeScale > 0) StartedAction();
                else PlayerControllerInput.instance.AddToUnscaledActions(3, StartedAction);
            }
            else if (context.canceled)
            {
                if (Time.timeScale > 0) CanceledAction();
                else PlayerControllerInput.instance.AddToUnscaledActions(1, CanceledAction);
            }

            void StartedAction()
            {
                if (yInput > 0f) CheckAimUp();
                else if (yInput < 0f) CheckAimDown();
            }

            void CanceledAction()
            {
                if (aimState == AngleAim.None && aimUpDown > 0)
                    aimUpDown = 0;
            }
        }
        public void OnMorphball(InputAction.CallbackContext context)
        {
            if (context.started && groundState != GroundState.Morphball && Time.timeScale > 0)
                DoMorph();
        }
        public void OnRun(InputAction.CallbackContext context)
        {
            if (!groundChecker.isGrounded) return;

            if (context.started)
            {
                if (onStand && isMoving)
                    playerRunning.runningState = RunningState.Running;
            }
            else if (context.canceled)
            {
                if (onStand && isMoving)
                    StartCoroutine("WaitShinespark", playerRunning.runningState);
            }
        }
        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (groundState != GroundState.Crouched)
                    jumpController.Jump();
            }
            else if (context.canceled)
            {
                if (groundState != GroundState.Crouched)
                    jumpController.StopJump();
            }
        }

        public void OnAngleAimUp(InputAction.CallbackContext context)
        {
            if (context.started)
                DoAngleAimUp();
            else if (context.canceled)
                AngleAimUpCanceled();

        }
        public void OnAngleAimDown(InputAction.CallbackContext context)
        {
            if (context.started)
                DoAngleAimDown();
            else if (context.canceled)
                AngleAimDownCanceled();
        }

        public void OnMoonWalk(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (groundState == GroundState.Stand && groundChecker.isGrounded)
                {
                    groundState = GroundState.MoonWalk;
                }
            }
            else if (context.canceled)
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