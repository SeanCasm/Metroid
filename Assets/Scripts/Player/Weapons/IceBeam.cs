using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Player.Weapon;
using MetroidDX.Enemies;

public class IceBeam : Beam
{
    [SerializeField] AudioClip freezeClip;
    #region Unity Methods
    new void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth health = other.GetComponent<EnemyHealth>();
            if (health != null)
            {
                TryDoFreeze(health);
                if (!rejected) { Instantiate(impactPrefab, transform.position, Quaternion.identity, null); base.BackToGun(); }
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
            if (health.freezed && !health.unFreezing) health.Take(damage);
            health.FreezeMe();
        }
        else rejected = true;
    }
}
