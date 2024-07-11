using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class Missile : Projectil, IRejectable, IEnemyStunner
    {
        #region Unity methods
        new void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag(Utilities.groundTag) && beamType == WeaponType.SuperMissile)
            {
                GameEvents.instance.MissileImpact(transform.position);
            }
            base.OnTriggerEnter2D(collision);
        }

        #endregion
        public int Stun()
        {
            return 2;
        }
    }
}
