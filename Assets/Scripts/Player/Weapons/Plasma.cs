using System.Collections;
using System.Collections.Generic;
using MetroidDX.Enemies;
using MetroidDX.Game.Health;
using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class Plasma : Projectil
    {
        #region Unity methods
        new private void Awake()
        {
            base.Awake();
        }
        new void OnEnable()
        {
            base.OnEnable();
        }
        new void FixedUpdate()
        {
            base.FixedUpdate();
        }
        new void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Enemy"))
            {
                EnemyHealth health = collision.GetComponent<EnemyHealth>();
                if (health == null) Reject();
                if (health != null)
                {
                    TryDoDamage(damage, health, beamType);
                    if (rejected) Reject();
                }
            }
            //else if ((collision.IsTouching(floorCol) && collision.tag == "Suelo")) FloorCollision();
        }
        new void OnBecameInvisible()
        {
            base.OnBecameInvisible();
        }
        #endregion 
    }
}
