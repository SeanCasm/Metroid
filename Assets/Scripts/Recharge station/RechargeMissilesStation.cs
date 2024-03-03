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
            if (other.CompareTag("Player"))
            {
                bool hasHandCannon = other.transform.root.TryGetComponent(out handCannon);

                if (!hasHandCannon || handCannon.MissilesReserveIsFulled)
                    return;

                base.OnTriggerEnter2D(other);

                if (IsPreparedToInteract)
                {
                    base.EnableAnimation();
                    StartCoroutine(Recharge());
                }
            }
        }
        IEnumerator Recharge()
        {
            yield return new WaitForSeconds(.25f);
            while (!handCannon.MissilesReserveIsFulled)
            {
                yield return new WaitForSeconds(.025f);
                handCannon.UpdateMissiles(1);
            }
            yield return new WaitForSeconds(.25f);
            base.Completed("Missiles fully reloaded");
        }
    }
}