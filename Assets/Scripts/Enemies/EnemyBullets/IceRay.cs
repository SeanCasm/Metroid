using UnityEngine;
namespace MetroidDX.Enemies
{
    public class IceRay : Weapon
    {
        new private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                IFreezeable ifreezeable = other.gameObject.GetComponentInParent<IFreezeable>();
                ifreezeable.FreezeMe(Damage);
                BackToGun();
            }
            else if (other.CompareTag(Utilities.groundTag))
            {
                BackToGun();
            }
        }
    }
}
