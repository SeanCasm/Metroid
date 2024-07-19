using UnityEngine;

namespace MetroidDX.Game.Scenario
{
    public class BeamBlock : CrumbleBlock
    {
        public override void Break(WeaponType weapon, System.Action<Vector2> onCollide, Vector2 impactPoint)
        {
            anim.SetTrigger("Destroy");
            onCollide?.Invoke(impactPoint);
        }
    }
}