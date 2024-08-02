using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Enemies.AI
{
    public class Owtch : EnemyGrounded
    {
        [Tooltip("This multiply the current speed when the player is detected around this enemy.")]
        [SerializeField] float speedMultiplier;
        [Tooltip("Time to hide after hits the player")]
        [SerializeField] float timeToReachUnderground;
        [Tooltip("Time it takes to get out underground.")]
        [SerializeField] float timeUnderground = 3;
        [SerializeField] float spriteHeight;
        [SerializeField] UnityEvent<bool> onHide;
        private bool isHiding;
        private new void Awake()
        {
            base.Awake();
            CurrentSpeed = speed;
            myHealth.OnDamage = Hide;
        }
        private void Update()
        {
            if (!isHiding)
            {
                base.UpdateCheck();
                if (wallInFront)
                    Animation_Flip();
            }
        }
        protected override void FlipEnd()
        {
            BackToNormalSpeed();
            base.FlipEnd();
        }
        private void FixedUpdate()
        {
            if (!isHiding)
                base.OnFixedUpdate();
            else
                base.SetVelocity(Vector2.zero);
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player") && !isHiding)
                Hide();
        }
        void Hide()
        {
            if (myHealth.MyHealth > 0)
                StartCoroutine(HideMe());
        }
        void BackToNormalSpeed()
        {
            CurrentSpeed = speed;
        }
        private IEnumerator HideMe()
        {
            isHiding = true;
            base.SetVelocity(Vector2.zero);
            float timeElapsed = 0;
            float positionAux = transform.position.y;
            float targetUnderground = transform.position.y - spriteHeight;
            CurrentSpeed *= speedMultiplier;
            onHide?.Invoke(false);
            while (timeElapsed <= timeToReachUnderground)
            {
                float y = Mathf.Lerp(transform.position.y, targetUnderground, timeElapsed / timeToReachUnderground);
                transform.position = new(transform.position.x, y);
                yield return null;
                timeElapsed += Time.deltaTime;
            }
            timeElapsed = 0;
            yield return new WaitForSeconds(timeUnderground);
            onHide?.Invoke(true);
            while (timeElapsed <= timeToReachUnderground)
            {
                float y = Mathf.Lerp(transform.position.y, positionAux, timeElapsed / timeToReachUnderground);
                transform.position = new(transform.position.x, y);
                yield return null;
                timeElapsed += Time.deltaTime;
            }
            isHiding = false;
            Invoke(nameof(BackToNormalSpeed), 3);
        }
    }
}