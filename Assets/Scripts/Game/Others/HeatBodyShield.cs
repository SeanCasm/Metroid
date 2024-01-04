using System.Collections;
using UnityEngine;

namespace MetroidDX.Enemies
{
    public class HeatBodyShield : BodyShield
    {
        [SerializeField] float resistence = 120;
        [SerializeField] Collider2D shieldCollider;
        [SerializeField] GameObject shieldBackground;
        Material material;
        float currentResistence;
        private void Start()
        {
            currentResistence = resistence;
            material = GetComponent<SpriteRenderer>().material;
        }
        public override void OnHit(float damage)
        {
            currentResistence -= damage;
            material.SetFloat("_Fade", currentResistence / resistence);
            if (currentResistence <= 0)
            {
                currentResistence = 0;

                StartCoroutine(FadeShield());
            }
        }
        IEnumerator FadeShield()
        {
            float fade = 0;
            float elapsedTime = 0;

            shieldBackground.SetActive(false);
            shieldCollider.enabled = false;
            yield return new WaitForSeconds(3);
            shieldBackground.SetActive(true);
            while (fade <= 1)
            {
                fade = Mathf.Lerp(0, 1, elapsedTime / 1);
                elapsedTime += Time.deltaTime;
                material.SetFloat("_Fade", fade);
                yield return null;
            }
            currentResistence = resistence;
            shieldCollider.enabled = true;
        }
    }
}