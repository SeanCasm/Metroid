using UnityEngine;
namespace MetroidDX.Enemies
{
    public class BodyShield : MonoBehaviour, IShield
    {
        public InvulnerableFields inv;
        public bool CheckRejection(Player.Weapon.Weapon projectil)
        {
            bool rejected = projectil.BeamType switch
            {
                WeaponType.Beam => inv.beams,
                WeaponType.Plasma => inv.plasma,
                WeaponType.Missile => inv.missiles,
                WeaponType.SuperMissile => inv.supers,
                WeaponType.Bomb => inv.bombs,
                WeaponType.PowerBomb => inv.powerBombs,
                WeaponType.Spazer => inv.spazer,
                _ => false,
            };

            if (!rejected)
                OnHit(projectil.Damage);

            return rejected;
        }

        public virtual void OnHit(int damage)
        {

        }
    }
}

