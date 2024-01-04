using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Game.Weapon;
using MetroidDX.Enemies;
using MetroidDX.Game;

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

        public void TryDoDamage(float damage, Health<float> health, WeaponType beamType)
        {
            switch (beamType)
            {
                case WeaponType.Beam:
                    if (!health.inv.beams) health.Take(damage);
                    else rejected = true;
                    break;
                case WeaponType.Plasma:
                    if (!health.inv.plasma) health.Take(damage);
                    else rejected = true;
                    break;
                case WeaponType.Missile:
                    if (!health.inv.missiles) health.Take(damage);
                    else rejected = true;
                    break;
                case WeaponType.SuperMissile:
                    if (!health.inv.supers) health.Take(damage);
                    else rejected = true;
                    break;
                case WeaponType.Bomb:
                    if (!health.inv.bombs) health.Take(damage);
                    break;
                case WeaponType.PoweBomb:
                    if (!health.inv.powerBombs) health.Take(damage);
                    break;
                case WeaponType.Spazer:
                    if (!health.inv.spazer) health.Take(damage);
                    break;
            }
            health.SetDide(transform.position.x);
        }
        protected void TryAvoidBodyShield(WeaponType beamType, BodyShield shield)
        {
            InvulnerableFields inv = shield.inv;
            switch (beamType)
            {
                case WeaponType.Beam:
                    if (inv.beams) rejected = true;
                    break;
                case WeaponType.Plasma:
                    if (inv.plasma) rejected = true;
                    break;
                case WeaponType.Missile:
                    if (inv.missiles) rejected = true;
                    break;
                case WeaponType.SuperMissile:
                    if (inv.supers) rejected = true;
                    break;
                case WeaponType.Bomb:
                    if (inv.bombs) rejected = true;
                    break;
                case WeaponType.PoweBomb:
                    if (inv.powerBombs) rejected = true;
                    break;
                case WeaponType.Spazer:
                    if (inv.spazer) rejected = true;
                    break;
            }
            if (rejected)
                shield.OnHit(damage);
        }
    }
}
public enum WeaponType { Missile, SuperMissile, Beam, IceBeam, Plasma, Bomb, PoweBomb, Spazer, All }