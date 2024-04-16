using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class SuperMissile : Projectil, IRejectable, IEnemyStunner
    {
        new void OnTriggerEnter2D(Collider2D collision)
        {
            base.OnTriggerEnter2D(collision);
            if (collision.CompareTag(Utilities.groundTag) && beamType == WeaponType.SuperMissile)
            {
                GameEvents.instance.OnMissileImpact?.Invoke(transform.position);
            }
        }
        public int Stun()
        {
            return 3;
        }
    }
}