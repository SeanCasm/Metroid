using System.Collections;
using MetroidDX.Player;
using UnityEngine;

namespace MetroidDX.Game.Scenario
{
    public class RechargeMissilesStation : Station
    {
        private HandCannon handCannon;
        new void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                bool hasHandCannon = other.transform.root.TryGetComponent(out handCannon);

                if (!hasHandCannon || handCannon.MissilesReserveIsFulled())
                    return;

                base.OnTriggerEnter2D(other);

                if (IsPreparedToInteract)
                    base.EnableAnimation();
            }
        }
        protected override void Animation_InitCharge()
        {
            base.Animation_InitCharge();
            StartCoroutine(Recharge());
        }
        IEnumerator Recharge()
        {
            yield return new WaitForSeconds(.2f);
            while (!handCannon.MissilesReserveIsFulled())
            {
                yield return new WaitForSeconds(.025f);
                handCannon.UpdateMissiles(2);
            }
            base.Completed("Missiles fully reloaded");
        }
    }
}