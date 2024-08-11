using System.Collections;
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    /// <summary>
    /// Kamikaze specialized unit
    /// </summary>
    public class PKSUnit02AI : PKSUnitAI
    {
        [SerializeField] float fadeSpeed, timeToExplode = .5f;
        [SerializeField] Material explosionMaterial;
        public bool IsExploding { get; private set; }
        float elapsedExplodingTime = 0;
        protected override void OnPlayerDetected()
        {
            pDetect.Pause = true;
            IsExploding = true;
            direction = pDetect.PlayerDirection(transform.position);
            StartCoroutine(nameof(Explode));
            currentState = State.Attack;
        }

        private new void Update()
        {
            base.Update();
            switch (currentState)
            {
                case State.Patrol:
                    CurrentSpeed = 0;
                    break;
                case State.Follow:

                    break;
                case State.Attack:
                    elapsedExplodingTime += Time.deltaTime;
                    if (elapsedExplodingTime >= timeToExplode)
                        myHealth.Take(999);
                    if (CurrentSpeed != chasingSpeed)
                        CurrentSpeed = Accelerate(chasingSpeed);

                    break;
            }
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.groundTag) || other.CompareTag(Utilities.playerTag))
                myHealth.Take(999);
        }
        void FixedUpdate()
        {
            switch (currentState)
            {
                case State.Patrol:
                    base.SetVelocity(CurrentSpeed * direction);
                    break;
                case State.Follow:
                    base.SetVelocity(CurrentSpeed * direction);
                    break;
                case State.Attack:
                    base.SetVelocity(CurrentSpeed * direction);
                    break;
            }
        }
        private IEnumerator Explode()
        {
            spriteRenderer.material = explosionMaterial;
            while (true)
            {
                spriteRenderer.material.SetFloat("_Fade", .2f);
                yield return new WaitForSeconds(fadeSpeed);
                spriteRenderer.material.SetFloat("_Fade", 1f);
                yield return new WaitForSeconds(fadeSpeed);
            }
        }
    }
}
