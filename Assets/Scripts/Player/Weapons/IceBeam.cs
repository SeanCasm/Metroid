using UnityEngine;
using MetroidDX.Player.Weapon;
using MetroidDX.Enemies;

public class IceBeam : Beam
{
    [SerializeField] GameObject freezed;
    #region Unity Methods
    new void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(Utilities.enemyTag))
        {
            if (other.TryGetComponent<EnemyHealth>(out var health))
            {
                TryDoFreeze(health);
                if (!rejected)
                {
                    Vector2 impactPoint = GetImpactPoint("Hurt");
                    base.CreateImpact(impactPoint);
                    base.BackToGun();
                }
                else Reject();
            }
            return;
        }
        else base.CheckForCollisions(other);
    }
    #endregion
    private void TryDoFreeze(EnemyHealth health)
    {
        if (!health.inv.freeze)
        {
            if (health.IsFreezed || health.unFreezing) health.Take(Damage);
            health.FreezeMe();
            Instantiate(freezed);
        }
        else rejected = true;
    }
}
