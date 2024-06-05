using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace MetroidDX.Player.Habilities
{
    public class Jump : MonoBehaviour
    {
        [SerializeField] protected float cooldownTime = 2f;
        [SerializeField] protected JumpController jumpController;
        [Header("UI elements")]
        [SerializeField] protected UnityEvent<float> cooldownUpdate;
        private Coroutine cooldown;
        public void StartCooldown(float waitBeforeCooldown = 0)
        {
            cooldownUpdate?.Invoke(0);
            cooldown ??= StartCoroutine(Cooldown(waitBeforeCooldown));
            OnCooldownStart();
        }
        protected IEnumerator Cooldown(float waitBefore = 0)
        {
            yield return new WaitForSeconds(waitBefore);
            float elapsedTime = 0;
            while (elapsedTime < cooldownTime)
            {
                yield return new WaitForEndOfFrame();
                elapsedTime += Time.deltaTime;
                cooldownUpdate?.Invoke(elapsedTime / cooldownTime);
            }
            OnCooldownCompleted();
            cooldown = null;
        }
        protected virtual void OnCooldownStart()
        {

        }
        protected virtual void OnCooldownCompleted()
        {

        }
    }
}