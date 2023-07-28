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
            pDetect.OnDetection += () => curState = CurrentState.Charging;
            currentSpeed = speed;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= () => curState = CurrentState.Charging;
        }
        private void Update()
        {
            UpdateCheck();
        }
        private void FixedUpdate()
        {
            switch (curState)
            {
                case CurrentState.Default:
                    rigid.velocity = new Vector2(currentSpeed, rigid.velocity.y);
                    break;
                case CurrentState.Charging:
                    rigid.velocity = new Vector2(0f, 0f);
                    break;
                case CurrentState.Ramming:
                    rigid.velocity = new Vector2(currentSpeed * 1.85f, rigid.velocity.y);
                    break;
            }
        }
        private void LateUpdate()
        {
            anim.SetBool("detected", curState == CurrentState.Charging);
            anim.SetBool("prepared", curState == CurrentState.Ramming);
        }
        #endregion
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
