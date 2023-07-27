using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Game.Weapon;
using MetroidDX.Game.Health;

namespace MetroidDX.Player.Weapon
{
    public class Weapon : WeaponBase<float>, IPlayerWeapon
    {
        public float hotPoints;
        [SerializeField] protected int iD, tier;
        [SerializeField] protected WeaponType beamType;
        public WeaponType BeamType => beamType;
        protected bool rejected;
        public int ID { get => iD; }

        public int weaponTier => tier;

        public void TryDoDamage(float damage, IDamageable<float> healthManager, WeaponType beamType, IInvulnerable iInvulnerable)
        {
            switch (beamType)
            {
                case WeaponType.Beam:
                    if (!iInvulnerable.InvBeams) healthManager.Take(damage);
                    else rejected = true;
                    break;
                case WeaponType.Plasma:
                    if (!iInvulnerable.InvPlasma) healthManager.Take(damage);
                    else rejected = true;
                    break;
                case WeaponType.Missile:
                    if (!iInvulnerable.InvMissiles) healthManager.Take(damage);
                    else rejected = true;
                    break;
                case WeaponType.SuperMissile:
                    if (!iInvulnerable.InvSuperMissiles) healthManager.Take(damage);
                    else rejected = true;
                    break;
                case WeaponType.Bomb:
                    if (!iInvulnerable.InvBombs) healthManager.Take(damage);
                    break;
                case WeaponType.SuperBomb:
                    if (!iInvulnerable.InvSuperBombs) healthManager.Take(damage);
                    break;
                case WeaponType.Spazer:
                    if (!iInvulnerable.InvSpazer) healthManager.Take(damage);
                    break;
            }
            healthManager.SetDide(transform.position.x);
        }
        protected void TryAvoidBodyShield(WeaponType beamType, IInvulnerable iInvulnerable)
        {
            switch (beamType)
            {
                case WeaponType.Beam:
                    if (iInvulnerable.InvBeams) rejected = true;
                    break;
                case WeaponType.Plasma:
                    if (iInvulnerable.InvPlasma) rejected = true;
                    break;
                case WeaponType.Missile:
                    if (iInvulnerable.InvMissiles) rejected = true;
                    break;
                case WeaponType.SuperMissile:
                    if (iInvulnerable.InvSuperMissiles) rejected = true;
                    break;
                case WeaponType.Bomb:
                    if (iInvulnerable.InvBombs) rejected = true;
                    break;
                case WeaponType.SuperBomb:
                    if (iInvulnerable.InvSuperBombs) rejected = true;
                    break;
                case WeaponType.Spazer:
                    if (iInvulnerable.InvSpazer) rejected = true;
                    break;
            }
        }
    }
}
public enum WeaponType { Missile, SuperMissile, Beam, IceBeam, Plasma, Bomb, SuperBomb, Spazer, All }