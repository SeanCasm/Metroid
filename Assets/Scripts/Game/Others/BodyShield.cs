using MetroidDX.Game.Weapon;
using MetroidDX.Player.Weapon;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class BodyShield : MonoBehaviour, IShield
    {
        public InvulnerableFields inv;
        public bool CheckRejection(WeaponBase projectil)
        {
            bool rejected = projectil.BeamType switch
            {
                WeaponType.Beam => inv.beams,
                WeaponType.Plasma => inv.plasma,
                WeaponType.Missile => inv.missiles,
                WeaponType.SuperMissile => inv.supers,
                WeaponType.Bomb => inv.bombs,
                WeaponType.PoweBomb => inv.powerBombs,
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

