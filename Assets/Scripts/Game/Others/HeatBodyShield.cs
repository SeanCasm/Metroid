using System.Collections;
using MetroidDX.Player.Weapon;
using UnityEngine;

namespace MetroidDX.Enemies
{
    public class HeatBodyShield : MonoBehaviour, IShield
    {
        public InvulnerableFields hittableBy;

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
        public void OnHit(float damage)
        {
            currentResistence -= damage;

            if (currentResistence <= 0)
            {
                currentResistence = 0;
                StartCoroutine(FadeShield());
            }
            material.SetFloat("_Fade", currentResistence / resistence);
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

        public bool CheckRejection(Projectil projectil)
        {
            bool canHit = projectil.BeamType switch
            {
                WeaponType.Beam => hittableBy.beams,
                WeaponType.Plasma => hittableBy.plasma,
                WeaponType.Missile => hittableBy.missiles,
                WeaponType.SuperMissile => hittableBy.supers,
                WeaponType.Bomb => hittableBy.bombs,
                WeaponType.PoweBomb => hittableBy.powerBombs,
                WeaponType.Spazer => hittableBy.spazer,
                _ => true,
            };
            if (canHit)
                OnHit(projectil.Damage);

            return canHit;
        }
    }
}