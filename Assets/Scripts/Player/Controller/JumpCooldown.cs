using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace MetroidDX.Player.Habilities
{
    public class JumpCooldown : MonoBehaviour
    {
        [SerializeField] protected float updateRate = 2f;
        [SerializeField] protected JumpController jumpController;
        [SerializeField] protected byte maxCount = 3;
        [Header("UI elements")]
        [SerializeField] protected UnityEvent<int, int> cooldownUpdate;
        protected byte count;
        private Coroutine cooldown;
        private void Start()
        {
            count = maxCount;
        }
        public void UpdateCount()
        {
            count--;
            cooldownUpdate?.Invoke(count, maxCount);
            cooldown ??= StartCoroutine(nameof(Cooldown));
            if (count == 0)
                OnMinimumCount();
        }
        protected IEnumerator Cooldown()
        {
            while (count < maxCount)
            {
                yield return new WaitForSeconds(updateRate);
                count++;
                OnCountUpdate();
                cooldownUpdate?.Invoke(count, maxCount);
            }
            cooldown = null;
        }
        protected virtual void OnMinimumCount()
        {

        }
        protected virtual void OnCountUpdate()
        {

        }
    }
}