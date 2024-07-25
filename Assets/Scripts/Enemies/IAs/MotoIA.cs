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
            Charging, Attacking, Default
        }
        #endregion
        #region Unity Methods
        new void Awake()
        {
            base.Awake();
            pDetect.OnDetection += StartCharge;
            CurrentSpeed = speed;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= StartCharge;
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
            Anim.SetBool("Attack", curState == CurrentState.Attacking);
            Anim.SetBool("Charge", curState == CurrentState.Charging);
            Anim.SetBool("Flip", isChangingDirection);
        }
        #endregion
        private void StartCharge()
        {
            if (curState != CurrentState.Default)
                return;
            StartCoroutine(SmoothSpeedUpdate(chargingSpeed));
            curState = CurrentState.Charging;
        }
        public void Charged()
        {
            curState = CurrentState.Attacking;
            Invoke(nameof(StopAttack), 3f);
        }
        new void Animation_Flip()
        {
            base.Animation_Flip();
            StopAllCoroutines();

            StopAttack();
        }
        private void StopAttack()
        {
            StartCoroutine(SmoothSpeedUpdate(speed));
            pDetect.Pause = false;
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
