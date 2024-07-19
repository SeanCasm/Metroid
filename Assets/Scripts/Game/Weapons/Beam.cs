using System.Collections;
using MetroidDX.Scriptables;
using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class Beam : Projectil
    {
        [SerializeField] ChargeConfig chargeConfig;
        public ChargeConfig ChargeConfig => chargeConfig;
        private new void OnEnable()
        {
            Invoke(nameof(StartFadeOut), Lifetime - .25f);
            base.OnEnable();
        }
        protected void StartFadeOut()
        {
            StartCoroutine(FadeOut());
        }

        private void OnDisable()
        {
            GetComponent<SpriteRenderer>().color = Color.white;
            CancelInvoke(nameof(StartFadeOut));
            StopCoroutine(FadeOut());
        }
        IEnumerator FadeOut()
        {
            float timeElapsed = 0;
            float time = .25f;
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            while (timeElapsed < time)
            {
                float alpha = Mathf.Lerp(1, 0, timeElapsed / time);
                spriteRenderer.color = new(1, 1, 1, alpha);
                yield return null;
                timeElapsed += Time.deltaTime;
            }
            base.BackToGun();
        }
    }
}