using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MetroidDX.Game.Interactable
{
    public class LaserHit : MonoBehaviour
    {
        [SerializeField] float rateInSeconds;
        [SerializeField] float slowApplied = .5f;
        Dictionary<int, ISlowable> slowable = new();
        Dictionary<int, IBurnable> burnable = new();
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                var burnableInterface = other.GetComponentInParent<IBurnable>();
                var slowableInterface = other.GetComponentInParent<ISlowable>();

                slowableInterface?.ApplySlow(slowApplied);
                burnableInterface?.TakeByBurn(1, rateInSeconds, burnType: BurnType.Laser);

                int id = other.GetInstanceID();
                slowable.Add(id, slowableInterface);
                burnable.Add(id, burnableInterface);
            }
            else if (other.CompareTag(Utilities.enemyTag))
            {
                var burnableInterface = other.GetComponent<IBurnable>();
                var slowableInterface = other.GetComponent<ISlowable>();

                slowableInterface?.ApplySlow(slowApplied);
                burnableInterface?.TakeByBurn(1, rateInSeconds, burnType: BurnType.Laser);

                int id = other.GetInstanceID();
                slowable.Add(id, slowableInterface);
                burnable.Add(id, burnableInterface);
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag) || other.CompareTag(Utilities.enemyTag))
            {
                int id = other.GetInstanceID();
                if (slowable.ContainsKey(id))
                {
                    var value = slowable[id];
                    value?.RevokeSlow();
                    slowable.Remove(id);
                }
                if (burnable.ContainsKey(id))
                {
                    var value = burnable[id];
                    value?.StopBurn();
                    burnable.Remove(id);
                }
            }
        }
        void DisableEffects()
        {
            slowable.Values.ToList().ForEach(s => s.RevokeSlow());
            burnable.Values.ToList().ForEach(b => b.StopBurn());
        }
        private void OnDisable()
        {
            DisableEffects();
        }
    }
}
