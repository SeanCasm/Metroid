using System.Collections;
using MetroidDX.Enemies;
using MetroidDX.Events;
using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Player
{
    public class PlayerKnockBack : MonoBehaviour
    {
        #region Properties

        [Header("References")]

        [SerializeField] PlayerHealth health;
        [SerializeField] UnityEvent OnPlayerHurt;
        [SerializeField] PlayerController player;
        #endregion
        #region Private Methods
        public void PowerBombHit(float xPosition)
        {
            ApplyKnockBack(xPosition, 0, true);
        }
        private void OnEnable()
        {
            PlayerEvents.current.OnPlayerDeathStart += OnDeath;
        }
        private void OnDisable()
        {
            PlayerEvents.current.OnPlayerDeathStart -= OnDeath;
        }
        public void TryHitPlayer(int damage, float xPosition, InvulnerableFields inv, float stunProb = 0)
        {
            var powerState = GetComponentInParent<PlayerPowerState>();

            bool onScrew = powerState.currentPower == PowerState.ScrewAttack;
            bool onShinespark = powerState.currentPower == PowerState.Shinespark;
            bool onSpeedBooster = powerState.currentPower == PowerState.SpeedBooster;

            if (onScrew && !inv.screw)
                return;
            if (onShinespark && !inv.shinespark)
                return;
            if (onSpeedBooster && !inv.speedBooster)
                return;
            if (health.Invulnerable)
                return;

            float prob = Random.Range(0f, 1f);
            bool stunned = prob <= stunProb;
            ApplyKnockBack(xPosition, damage, stunned);
        }

        public void TryHitPlayer(int damage, float xPosition, float stunProb = 0, bool ignoreInvulnerability = false)
        {
            var powerState = GetComponentInParent<PlayerPowerState>();

            if (powerState.currentPower == PowerState.MorphShield)
                return;

            bool onShinespark = powerState.currentPower == PowerState.Shinespark;
            bool onSpeedBooster = powerState.currentPower == PowerState.SpeedBooster;

            if (onShinespark || onSpeedBooster)
                return;
            if (health.Invulnerable && !ignoreInvulnerability)
                return;

            float prob = Random.Range(0f, 1f);
            bool stunned = prob <= stunProb;
            ApplyKnockBack(xPosition, damage, stunned);
        }
        void OnDeath()
        {
            Destroy(this);
        }
        private void ApplyKnockBack(float collisionX, int damage, bool stunned = false)
        {
            GetComponentInParent<AudioSource>().Stop();
            health.Take(damage);

            if (health.IsFreezed)
                return;

            if (!health.stats.HasHealth())
                return;

            if (!player.enabled)
                player.enabled = true;

            int direction = collisionX >= transform.position.x ? -1 : 1;

            OnPlayerHurt?.Invoke();
            PlayerDamageInfo knockbackInfo = new()
            {
                direction = direction,
                isStunned = stunned
            };
            StartCoroutine(nameof(ApplyKnockBackCurve), knockbackInfo);
        }
        private IEnumerator ApplyKnockBackCurve(PlayerDamageInfo knockbackInfo)
        {
            float time = .25f;

            player.ApplyDamageState(knockbackInfo);

            Vector2 initialPosition = transform.position;
            Vector2 target = new(initialPosition.x + (0.16f * knockbackInfo.direction), initialPosition.y);
            float elapsedTime = 0;
            player.Rigid.MovePosition(initialPosition + Vector2.up * .1f);
            while (elapsedTime <= time)
            {
                player.Rigid.gravityScale = 0;

                Vector2 newPos = new(
                    Mathf.Lerp(initialPosition.x, target.x, elapsedTime / time),
                    initialPosition.y + (.01f * Mathf.Sin(elapsedTime / time * Mathf.PI))
                );

                player.Rigid.MovePosition(newPos);
                yield return new WaitForFixedUpdate();
                elapsedTime += Time.fixedDeltaTime;
            }
            if (knockbackInfo.isStunned)
                player.ApplyStun();
            else
                player.RestoreValuesAfterHit();
        }
        #endregion
    }
    public struct PlayerDamageInfo
    {
        public int direction;
        public bool isStunned;
    }
}