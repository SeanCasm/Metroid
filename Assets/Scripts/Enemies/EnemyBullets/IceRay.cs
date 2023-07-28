using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.Health;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class IceRay : AimToPlayer
    {
        new private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                IFreezeable ifreezeable = other.GetComponentInParent<IFreezeable>();
                ifreezeable.FreezeMe();
                BackToShootPoint();
            }
            else if (other.CompareTag("Suelo"))
            {
                BackToShootPoint();
            }
        }
    }
}
