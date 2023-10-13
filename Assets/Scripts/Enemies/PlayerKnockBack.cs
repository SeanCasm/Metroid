using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MetroidDX.Enemies;
using MetroidDX.Events;
using MetroidDX.Player.Health;
using UnityEngine;
namespace MetroidDX.Player
{
    public class PlayerKnockBack : MonoBehaviour
    {
        #region Properties
        [SerializeField] PlayerHealth health;
        [SerializeField] SkinSwapper skinSwapper;
        [SerializeField] float knockBackPowUp, knockBackPowHor;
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

        public void TryHitPlayer(int damage, float xPosition, InvulnerableFields inv)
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
            if (health.invulnerable)
                return;

            float prob = Random.Range(0, 1);
            bool stunned = prob < skinSwapper.CurrentSuit.stuntProb;
            HitPlayer(transform.position.x, xPosition, damage, stunned);
        }

        public void TryHitPlayer(int damage, float xPosition)
        {
            bool onShinespark = powerState.currentPower == PowerState.Shinespark;
            bool onSpeedBooster = powerState.currentPower == PowerState.SpeedBooster;

            if (onShinespark || onSpeedBooster)
                return;
            if (health.invulnerable)
                return;

            HitPlayer(transform.position.x, xPosition, damage);
        }
        private void HitPlayer(float myXPosition, float collisionX, int damage, bool stunned = false)
        {
            audioSource.Stop();
            health.Take(damage);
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

            if (health.HasHealth)
            {
                PlayerEvents.current.ResetController();
                player.SetDamageState(new Vector2(dir * knockBackPowHor, knockBackPowUp), stunned);
            }
            else
            {
                player.SetDeathState();
            }
        }
        #endregion
    }
}