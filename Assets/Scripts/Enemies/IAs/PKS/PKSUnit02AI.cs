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
        [SerializeField] float kamikazeSpeed = 1.2f;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] Material explosionMaterial;
        private bool isExploding;
        float elapsedExplodingTime = 0;
        protected override void OnPlayerDetected()
        {
            if (PlayerDistance <= distanceToAttack)
            {
                currentState = State.Follow;
                if (!isExploding)
                {
                    isExploding = true;
                    direction = pDetect.PlayerDirection(transform.position);
                    StartCoroutine(nameof(Explode));
                }
            }
        }
        private new void Update()
        {
            if (isExploding)
            {
                elapsedExplodingTime += Time.deltaTime;
                if (elapsedExplodingTime >= timeToExplode)
                    health.Take(999);
                else
                    CurrentSpeed = base.Accelerate(chasingSpeed);
            }
            else
                base.Update();
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.groundTag) || other.CompareTag(Utilities.playerTag))
                health.Take(999);
        }
        protected override void FixedUpdate()
        {
            switch (currentState)
            {
                case State.Patrol:
                    base.SetVelocity(CurrentSpeed * direction);
                    break;
                case State.Follow:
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
