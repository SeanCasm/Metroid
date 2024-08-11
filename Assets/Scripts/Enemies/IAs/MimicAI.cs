using MetroidDX.Player;
using MetroidDX.Player.Weapon;
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class MimicAI : AtomicIA
    {
        protected override void Animation_Attack()
        {
            CurrentSpeed = 0;
            var shootPointNewPosition = SetShootpointPosition();
            Enemies.Weapon projectil = GetBeam(shootPointNewPosition);
            Fire(projectil);
        }
        void Fire(Enemies.Weapon projectil)
        {
            projectil.transform.SetParent(null);
            projectil.gameObject.SetActive(true);
            projectil.Direction = shootPoint.right;
            projectil.transform.rotation = shootPoint.rotation;
        }
        Enemies.Weapon GetBeam(Vector2 spawnPosition)
        {
            GameObject currentWeapon = pDetect.Controller.GetComponent<ISelectableWeapon>().GetSelectedBeam();
            GameObject weaponClone = Instantiate(currentWeapon, spawnPosition, Quaternion.identity, shootPoint);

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
        Vector2 SetShootpointPosition()
        {
            Vector3 target = pDetect.GetPlayerTransformCenter();
            Vector3 direction = target - shootPoint.position;
            shootPoint.position = transform.position + direction.normalized * .08f;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            shootPoint.rotation = Quaternion.Euler(new Vector3(0, 0, angle));

            return shootPoint.position;
        }
    }
}