using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class Vines : GroundElement
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                playerISlowable ??= other.GetComponentsInParent<ISlowable>();
                slowData.ApplySlow(playerISlowable);
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                slowData.RevokeSlow(playerISlowable);
            }
        }
    }
}