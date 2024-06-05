using System.Collections;
using MetroidDX.Game.Weapon;
using MetroidDX.Player.Weapon;
using UnityEngine;
using UnityEngine.Events;

namespace MetroidDX.Enemies
{
    public class HeatBodyShield : MonoBehaviour, IShield
    {
        public InvulnerableFields hittableBy;
        [SerializeField] int charges = 3;
        [SerializeField] float resistence = 120;
        [SerializeField] UnityEvent onDisabled, onEnabled;
        Material material;
        float currentResistence;
        bool cooldownActivated;
        private void Start()
        {
            currentResistence = resistence;
            material = GetComponent<SpriteRenderer>().material;
        }
        public void DestroyShield()
        {
            onDisabled?.Invoke();
            Destroy(gameObject);
        }
        public void OnHit(int damage)
        {
            if (charges == 0 && currentResistence == 0)
            {
                DestroyShield();
                return;
            }

            currentResistence -= damage;
            if (currentResistence <= 0)
                currentResistence = 0;

            if (currentResistence <= 0 && !cooldownActivated)
            {
                cooldownActivated = true;
                if (charges > 0)
                    StartCoroutine(FadeShield());
            }
            material.SetFloat("_Fade", currentResistence / resistence);
        }
        IEnumerator FadeShield()
        {
            float fade = 0;
            float time = 1;
            float elapsedTime = 0;

            onDisabled?.Invoke();
            yield return new WaitForSeconds(3);
            while (elapsedTime <= time)
            {
                fade = Mathf.Lerp(0, 1, elapsedTime / time);
                elapsedTime += Time.deltaTime;
                material.SetFloat("_Fade", fade);
                yield return null;
            }
            onEnabled?.Invoke();
            currentResistence = resistence;
            cooldownActivated = false;
            charges--;
        }

        public bool CheckRejection(WeaponBase projectil)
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
                _ => false,
            };
            if (canHit)
                OnHit(projectil.Damage);

            return !canHit;
        }
    }
}