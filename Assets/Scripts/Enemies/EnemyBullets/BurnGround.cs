using System;
using System.Collections;
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class BurnGround : MonoBehaviour
    {
        [SerializeField] GameObject bullet, fire;
        [SerializeField] LayerMask groundLayer;
        bool bulletCollided;
        Weapon bulletWeaponRef;
        public void Burn()
        {
            var obj = Instantiate(bullet, transform.position, Quaternion.identity, null);
            bulletWeaponRef = obj.GetComponent<Weapon>();
            bulletWeaponRef.GroundCollision.AddListener(OnCollision);
            bulletWeaponRef.Direction = Vector2.down;
        }
        void OnCollision()
        {
            StartCoroutine(nameof(CheckForGround));
        }
        IEnumerator CheckForGround()
        {
            Vector2 impactPosition = bulletWeaponRef.ImpactPoint;

            Instantiate(fire, impactPosition, Quaternion.identity, null);
            yield return new WaitForSeconds(.1f);
            while (!bulletCollided)
            {
                Instantiate(fire, impactPosition, Quaternion.identity, null);
                Instantiate(fire, impactPosition, Quaternion.identity, null);
                yield return new WaitForSeconds(.1f);

            }
        }
    }
}