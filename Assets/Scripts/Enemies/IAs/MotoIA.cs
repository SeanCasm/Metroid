using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class MotoIA : EnemyGrounded
    {
        [SerializeField] float chargingSpeed;
        #region Properties
        private CurrentState curState = CurrentState.Default;
        private enum CurrentState
        {
            Charging, Ramming, Default
        }
        #endregion
        #region Unity Methods
        new void Awake()
        {
            base.Awake();
            pDetect.OnDetection += OnCharge;
            CurrentSpeed = speed;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= OnCharge;
        }
        private void Update()
        {
            UpdateCheck();
        }
        private void FixedUpdate()
        {
            if (curState != CurrentState.Charging)
            {
                base.OnFixedUpdate();
            }
            else
                base.SetVelocity(Vector2.zero);

        }
        private void LateUpdate()
        {
            Anim.SetBool("Attack", curState == CurrentState.Ramming);
            Anim.SetBool("Charge", curState == CurrentState.Charging);
        }
        #endregion
        private void OnCharge()
        {
            if (curState != CurrentState.Default)
                return;
            StartCoroutine(SmoothSpeedUpdate(chargingSpeed));
            curState = CurrentState.Charging;
        }
        public void Charged()
        {
            curState = CurrentState.Ramming;
            enemyHealth.collideDamage *= 2;
            Invoke(nameof(StopRamming), 3f);
        }
        private void StopRamming()
        {
            StartCoroutine(SmoothSpeedUpdate(speed));
            pDetect.Pause = false;
            enemyHealth.collideDamage /= 2;
            curState = CurrentState.Default;
        }
        IEnumerator SmoothSpeedUpdate(float target)
        {
            float timeElapsed = 0;
            while (timeElapsed < .5f)
            {
                timeElapsed += Time.deltaTime;
                CurrentSpeed = Mathf.Lerp(CurrentSpeed, target, timeElapsed / .5f);
                yield return null;
            }
        }
    }
}
