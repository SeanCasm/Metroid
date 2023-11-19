using MetroidDX.Enemies;
using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Player
{
    public class PlayerKnockBack : MonoBehaviour
    {
        #region Properties
        [SerializeField] PlayerHealth health;
        [SerializeField] SkinSwapper skinSwapper;
        [SerializeField] float knockBackPowUp, knockBackPowHor;
        [SerializeField] UnityEvent OnPlayerHurt;
        private float dir;
        private PlayerController player;
        private AudioSource audioSource;
        private PlayerPowerState powerState;
        #endregion
        #region Unity Methods
        private void Start()
        {
            audioSource = GetComponentInParent<AudioSource>();
            player = GetComponentInParent<PlayerController>();
            powerState = GetComponentInParent<PlayerPowerState>();
        }
        #endregion
        #region Private Methods

        public void TryHitPlayer(int damage, float xPosition, InvulnerableFields inv, float stunProb = 0)
        {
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
            HitPlayer(transform.position.x, xPosition, damage, stunned);
        }

        public void TryHitPlayer(int damage, float xPosition, float stunProb = 0)
        {
            bool onShinespark = powerState.currentPower == PowerState.Shinespark;
            bool onSpeedBooster = powerState.currentPower == PowerState.SpeedBooster;

            if (onShinespark || onSpeedBooster)
                return;
            if (health.Invulnerable)
                return;

            float prob = Random.Range(0f, 1f);
            bool stunned = prob <= stunProb;
            HitPlayer(transform.position.x, xPosition, damage, stunned);
        }
        private void HitPlayer(float myXPosition, float collisionX, int damage, bool stunned = false)
        {
            audioSource.Stop();
            health.Take(damage);
            if (!health.HasHealth)
                return;

            if (!player.enabled)
                player.enabled = true;

            if (collisionX >= myXPosition)
            {
                dir = -1;
                player.LeftLook = false;
                player.OnLeft(false);
            }
            else
            {
                player.LeftLook = true;
                player.OnLeft(true);
                dir = 1;
            }

            OnPlayerHurt?.Invoke();
            player.SetDamageState(new Vector2(dir * knockBackPowHor, knockBackPowUp), stunned);
        }
        #endregion
    }
}