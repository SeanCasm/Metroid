using System.Collections;
using MetroidDX.Player;
using MetroidDX.Player.Weapon;
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class MimicAI : AtomicIA
    {
        [SerializeField] float shootPointOffset = .08f;
        [SerializeField] CircleCollider2D circle;
        [SerializeField] Transform shootPoint;
        protected override void Attack()
        {
            CurrentSpeed = 0;
            if (attackCoroutine != null)
                StopCoroutine(attackCoroutine);
            attackCoroutine = StartCoroutine(StartAttacking());
            Anim.SetBool("Attack", true);
        }
        protected override IEnumerator StartAttacking()
        {
            while (pDetect.IsDetected)
            {
                Enemies.Weapon projectil = GetBeam();
                yield return new WaitForSeconds(cooldownTime);
                LookAtPlayer();
                Fire(projectil);
            }
        }
        void Fire(Enemies.Weapon projectil)
        {
            projectil.transform.SetParent(null);
            projectil.gameObject.SetActive(true);
            projectil.Direction = shootPoint.right;
            projectil.transform.rotation = shootPoint.rotation;
        }
        Enemies.Weapon GetBeam()
        {
            GameObject currentWeapon = pDetect.SelectableWeapon.GetSelectedBeam();
            Vector2 position = transform.position + pDetect.PlayerDirection(transform.position) * (circle.radius + shootPointOffset);
            GameObject weaponClone = Instantiate(currentWeapon, position, Quaternion.identity, shootPoint);

            WeaponRobber newWeapon = new();
            Enemies.Weapon weapon = newWeapon.ConfigWeapon(weaponClone);

            var originalWeaponClass = weaponClone.GetComponent<Projectil>();
            var handCannonHeat = weaponClone.GetComponent<HandCannonHeat>();
            var poolChangesListener = weaponClone.GetComponent<PoolChangesListener>();

            Destroy(originalWeaponClass);
            Destroy(poolChangesListener);
            Destroy(handCannonHeat);

            return weapon;
        }
        void LookAtPlayer()
        {
            Vector3 target = pDetect.GetPlayerTransformCenter();
            Vector3 direction = target - shootPoint.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            shootPoint.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
        }
    }
}