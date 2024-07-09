using UnityEngine;
namespace MetroidDX.Enemies
{
    public class IceRay : Weapon
    {
        new private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.collider.CompareTag("Player"))
            {
                IFreezeable ifreezeable = other.gameObject.GetComponentInParent<IFreezeable>();
                ifreezeable.FreezeMe();
                BackToGun();
            }
            else if (other.collider.CompareTag("Suelo"))
            {
                BackToGun();
            }
        }
    }
}
