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
            bulletWeaponRef.direction = Vector2.down;
        }
        void OnCollision()
        {
            StartCoroutine(nameof(CheckForGround));
        }
        IEnumerator CheckForGround()
        {
            Vector2 impactPosition = bulletWeaponRef.ImpactPoint;
            Vector2 impactOffsetForWallCheck = new(impactPosition.x, impactPosition.y + .08f);
            var leftRay = Physics2D.Raycast(impactOffsetForWallCheck, Vector2.left, 100, groundLayer);
            var rightRay = Physics2D.Raycast(impactOffsetForWallCheck, Vector2.right, 100, groundLayer);
            float leftDistance = Math.Abs(impactPosition.x - leftRay.point.x);
            float rightDistance = Math.Abs(rightRay.point.x - impactPosition.x);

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