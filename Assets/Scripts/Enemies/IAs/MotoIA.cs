using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.IA
{
    public class MotoIA : EnemyGrounded
    {
        #region Properties
        [SerializeField] BoxCollider2D playerDetector;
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
            currentSpeed = speed;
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
                rigid.velocity = velocity;
            }
            else
                rigid.velocity = new Vector2(0f, 0f);

        }
        private void LateUpdate()
        {
            anim.SetBool("detected", curState == CurrentState.Charging);
            anim.SetBool("prepared", curState == CurrentState.Ramming);
        }
        #endregion
        private void OnCharge()
        {
            currentSpeed = speed * 2;
            curState = CurrentState.Charging;
        }
        public void Charged()
        {
            curState = CurrentState.Ramming;
            playerDetector.enabled = false;
            enemyHealth.collideDamage *= 2;
            Invoke("StopRamming", 3f);
        }
        private void StopRamming()
        {
            playerDetector.enabled = true;
            enemyHealth.collideDamage /= 2;
            curState = CurrentState.Default;
        }
    }
}
