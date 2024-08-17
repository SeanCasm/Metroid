using UnityEngine;
using MetroidDX.Player.Weapon;

public class IceBeam : Beam, IFreezingEmitter
{
    [SerializeField] GameObject freezed;

    public void InstantiateSoundEffect()
    {
        Instantiate(freezed);
    }

    public bool TryFreeze(IFreezeable freeze)
    {
        bool isFreezed = freeze.FreezeMe(Damage);
        if (isFreezed)
            InstantiateSoundEffect();
        else
            rejected = true;
        return isFreezed;
    }
    #region Unity Methods
    new void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(Utilities.enemyTag))
        {
            if (other.TryGetComponent<IFreezeable>(out var freeze))
            {
                bool effectApplied = TryFreeze(freeze);
                if (effectApplied)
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
                bool effectApplied = TryFreeze(freeze);
                if (effectApplied)
                {
                    Vector2 impactPoint = GetImpactPoint("Crumble");
                    base.CreateImpact(impactPoint);
                    base.BackToGun();
                }
            }
            else base.CheckForCollisions(other);
        }
        else base.CheckForCollisions(other);
    }
    #endregion
}
