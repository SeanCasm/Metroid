using MetroidDX.Enemies;
using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class Plasma : Beam
    {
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
    }
}
