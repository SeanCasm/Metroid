using MetroidDX.Enemies;
using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class ChargedIce : ChargedBeam
    {
        #region Unity Methods
        new void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy"))
            {
                EnemyHealth health = other.GetComponent<EnemyHealth>();
                if (health != null)
                {
                    TryDoFreeze(health);
                    if (!rejected)
                    {
                        Vector2 impactPoint = other.ClosestPoint(transform.position);
                        base.InstantiateImpactAndConfig(impactPoint);
                        base.BackToGun();
                    }
                    else Reject();
                }
                return;
            }
            else base.CheckCollisions(other);
        }
        new void OnBecameInvisible()
        {
            base.OnBecameInvisible();
        }
        #endregion
        private void TryDoFreeze(EnemyHealth health)
        {
            if (!health.inv.freeze)
            {
                if (health.freezed && !health.unFreezing) health.Take(Damage);
                health.FreezeMe();
            }
            else rejected = true;
        }
    }
}