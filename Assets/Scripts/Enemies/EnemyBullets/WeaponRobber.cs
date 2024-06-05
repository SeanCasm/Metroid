using MetroidDX.Player.Weapon;
using UnityEngine;

namespace MetroidDX.Enemies
{
    public class WeaponRobber
    {
        public WeaponRobber()
        {
        }
        public Enemies.Weapon ConfigWeapon(GameObject clonedWeapon)
        {
            var projectil = clonedWeapon.GetComponent<Projectil>();

            var weaponProperties = projectil.GetProperties();
            Enemies.Weapon newWeapon = clonedWeapon.AddComponent<Enemies.Weapon>();
            newWeapon.ApplyNewProperties(weaponProperties);
            return newWeapon;
        }
    }
}