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
            if (other.TryGetComponent<IFreezeable>(out var freeze))
            {
                TryDoFreeze(freeze);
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
        else if (other.CompareTag(Utilities.crumbleTag))
        {
            bool componentLocated = other.TryGetComponent<IFreezeable>(out var freeze);
            if (componentLocated)
            {
                TryDoFreeze(freeze);
                Vector2 impactPoint = GetImpactPoint("Crumble");
                base.CreateImpact(impactPoint);
                base.BackToGun();
            }
            else base.CheckForCollisions(other);
        }
        else base.CheckForCollisions(other);
    }
    #endregion
    private void TryDoFreeze(IFreezeable freeze)
    {
        bool isFreezed = freeze.FreezeMe(Damage);
        if (isFreezed)
            Instantiate(freezed);
        else
            rejected = true;
    }
}
