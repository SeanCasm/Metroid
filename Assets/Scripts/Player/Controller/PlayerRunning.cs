using MetroidDX.Events;
using UnityEngine;
using UnityEngine.InputSystem;
using MetroidDX.Player.Habilities;
using System.Collections;

namespace MetroidDX.Player
{
    public class PlayerRunning : MonoBehaviour
    {
        [SerializeField] PlayerController playerController;
        [Header("Running and Speed Booster config")]
        [SerializeField, Range(0, 200)] float speed = 88f;
        [SerializeField] SpeedBooster speedBoosterComp;
        [Tooltip("Standard running without any boost.")]
        [SerializeField, Range(0, 250)] float runningSpeed = 100;
        [Tooltip("Speed Booster max speed")]
        [SerializeField, Range(100, 350)] float speedBooster = 140;
        [SerializeField, Range(100, 350)] float maxSpeed;
        [SerializeField, Range(0.14f, 10)] float speedIncreaseOverTime = 1.5f;
        private Rigidbody2D rb;
        private float currentSpeed;
        public bool onSpeedBooster => currentSpeed == speedBooster;
        public RunningState runningState { get; set; } = RunningState.Default;
        public bool isRunning => runningState == RunningState.Running;

        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            currentSpeed = speed;
            maxSpeed = speed;
        }
        private void OnEnable()
        {
            PlayerEvents.current.onResetController += StopRun;
        }
        private void OnDisable()
        {
            PlayerEvents.current.onResetController -= StopRun;
        }
        public void StopRun()
        {
            currentSpeed = speed;
            rb.velocity = new Vector2(0, rb.velocity.y);
            runningState = RunningState.Default;
        }
        public void StopRunWhenChangingDirections()
        {
            StopRun();
            speedBoosterComp.CancelFade();
            speedBoosterComp.CancelTail();
        }

        public float RunningVelocity(float xInput, float slow) => xInput * (currentSpeed * slow) * Time.deltaTime;
        public float MoonWalkVelocity(float xInput, float slow) => xInput * (currentSpeed / 3 * slow) * Time.deltaTime;
        public void SetSpeedToDefault() => maxSpeed = runningSpeed;
        public void SetSpeedToBooster() => maxSpeed = speedBooster;
        public bool isMaxSpeedDefault => maxSpeed == runningSpeed;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="xInput">input value for x</param>
        /// <param name="currentSpeed">player current running speed</param>
        /// <param name="slow">slow value to movements</param>
        public void Run(float xInput, float slow)
        {
            if (xInput == 0)
            {
                currentSpeed = speed;
                speedBoosterComp.Cancel();
            }

            if (runningState != RunningState.Running)
                currentSpeed = speed;
            else
            if (runningState == RunningState.Running && slow == 1)
            {
                currentSpeed += speedIncreaseOverTime;
                if (currentSpeed >= maxSpeed)
                    currentSpeed = maxSpeed;

                // print($"Current speed:{currentSpeed} - Speed booster: {speedBooster} - Max speed: {maxSpeed}");
                if (currentSpeed >= speedBooster)
                    speedBoosterComp.StartTail();
            }
        }
        public void OnRun(InputAction.CallbackContext context)
        {
            if (!playerController.isMoving) return;

            if (context.started)
            {
                if (playerController.onStand && runningState == RunningState.Default)
                    runningState = RunningState.Running;
                else if (playerController.onStand && runningState == RunningState.Running)
                    StopRun();
            }
        }

    }
    public enum RunningState
    {
        Default, Running
    }
    public enum SparkSate
    {
        Charged, Prepared, Spark, None
    }
}