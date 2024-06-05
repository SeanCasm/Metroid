using MetroidDX.Game.UI;
using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class BeamCharged : Projectil
    {
        new void OnEnable()
        {
            base.OnEnable();
            // Invoke(nameof(BackToGun), lifeTime);
            // OverHeatBar.onFire.Invoke(hotPoints);
            // Direction = transform.parent.right;
            // transform.eulerAngles = transform.parent.eulerAngles;
        }
    }
}
