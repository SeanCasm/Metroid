using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using MetroidDX.Player.Health;
using UnityEngine;

namespace MetroidDX.Game.Scenario
{
    public class Fluid : MonoBehaviour
    {
        [SerializeField, Range(0, 1)] float slow = 0.8f;
        [SerializeField] bool waves;
        [SerializeField, Range(0, 10)] float distance = .02f;
        [SerializeField] float waveSpeed = .012f;
        protected PlayerHealth playerH;
        protected SkinSwapper skinSwapper;
        void Start()
        {
            if (waves)
                StartCoroutine(nameof(StartWaves));
        }
        private IEnumerator StartWaves()
        {
            float initialY = transform.position.y;
            float target = initialY - distance;
            float currentSpeed = waveSpeed;
            float minY = initialY - distance;
            float maxY = initialY;

            while (true)
            {
                float x = transform.parent.position.x;
                float currentY = Mathf.MoveTowards(transform.parent.position.y, target, currentSpeed * Time.deltaTime);

                transform.parent.position = new Vector2(x, currentY);

                float distanceToTarget = Mathf.Abs(currentY - target);
                float normalizedDistance = 1f - Mathf.Clamp01(distanceToTarget / distance);

                // Ajustar la velocidad usando una función exponencial
                float smoothFactor = 1f - Mathf.Pow(normalizedDistance, 2f);
                currentSpeed = waveSpeed * smoothFactor;
                float minSpeed = waveSpeed * 0.1f;
                if (currentSpeed <= minSpeed)
                    currentSpeed = minSpeed;

                if (currentY <= minY || currentY >= maxY)
                {
                    target = Mathf.Approximately(target, minY) ? maxY : minY;
                    yield return new WaitForSeconds(0.25f);
                    currentSpeed = waveSpeed;
                }

                yield return new WaitForFixedUpdate();
            }
        }




        protected void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player"))
            {
                ApplySlow(col);
                if (skinSwapper == null)
                    skinSwapper = col.GetComponentInParent<SkinSwapper>();
                skinSwapper.OnGravitySelected += PlayerUsingGravity;
            }
            else if (col.CompareTag("Enemy"))
            {
                ApplySlow(col);
            }
        }
        protected void OnTriggerExit2D(Collider2D col)
        {
            if (col.CompareTag("Player"))
            {
                RevokeSlow(col);
                skinSwapper.OnGravitySelected -= PlayerUsingGravity;
            }
            else if (col.CompareTag("Enemy"))
            {
                RevokeSlow(col);
            }
        }
        protected void OnDisable()
        {
            skinSwapper.OnGravitySelected -= PlayerUsingGravity;
        }
        private void PlayerUsingGravity(bool isUsing, Collider2D coll)
        {
            if (isUsing)
                RevokeSlow(coll);
            else
                ApplySlow(coll);
        }
        protected void RevokeSlow(Collider2D col)
        {
            col.GetComponentInParent<ISlowable>().RevokeSlow();
        }
        protected void ApplySlow(Collider2D col)
        {
            col.GetComponentInParent<ISlowable>().ApplySlow(slow);
        }
    }
}
