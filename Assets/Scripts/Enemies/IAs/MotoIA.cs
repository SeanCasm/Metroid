using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class MotoIA : EnemyGrounded
    {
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
            Anim.SetBool("detected", curState == CurrentState.Charging);
            Anim.SetBool("prepared", curState == CurrentState.Ramming);
        }
        #endregion
        private void OnCharge()
        {
            CurrentSpeed = speed * 2;
            curState = CurrentState.Charging;
        }
        public void Charged()
        {
            curState = CurrentState.Ramming;
            pDetect.Pause = true;
            enemyHealth.collideDamage *= 2;
            Invoke(nameof(StopRamming), 3f);
        }
        private void StopRamming()
        {
            pDetect.Pause = false;
            enemyHealth.collideDamage /= 2;
            CurrentSpeed = speed;
            curState = CurrentState.Default;
        }
    }
}
