using System.Collections;
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    /// <summary>
    /// Kamikaze specialized unit
    /// </summary>
    public class PKSUnit02AI : PKSUnitAI
    {
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] float fadeSpeed;
        [SerializeField] Material explosionMaterial;
        private bool isExploding;
        protected override void OnPlayerDetected()
        {
            if (PlayerDistance <= distanceToAttack)
            {
                currentState = State.Follow;
                if (!isExploding)
                    StartCoroutine(nameof(Explode));
            }
        }
        private void Update()
        {
            if (isExploding)
            {
                Explode();
            }
            else
            {
                base.Update();
            }
        }
        protected new void FixedUpdate()
        {
            switch (currentState)
            {
                case State.Patrol:
                    CurrentSpeed = speed;
                    base.SetVelocity(CurrentSpeed * direction);
                    break;
                case State.Follow:
                    CurrentSpeed = speed * 1.5f;
                    base.SetVelocity(CurrentSpeed * PlayerDirection);
                    break;
            }
        }
        private IEnumerator Explode()
        {
            isExploding = true;
            float i = 3;
            float d = fadeSpeed * 1.5f;
            spriteRenderer.material = explosionMaterial;
            while (i > 0)
            {
                spriteRenderer.material.SetFloat("_Fade", .2f);
                yield return new WaitForSeconds(fadeSpeed);
                spriteRenderer.material.SetFloat("_Fade", 1f);
                yield return new WaitForSeconds(fadeSpeed);
                if (i <= 1)
                    fadeSpeed = d;
                i -= Time.deltaTime + fadeSpeed * 2;
            }
            base.SetVelocity(Vector2.zero);
            enemyHealth.Take(999);
        }
    }
}
