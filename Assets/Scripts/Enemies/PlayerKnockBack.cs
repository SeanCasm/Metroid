using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using MetroidDX.Player.Health;
using MetroidDX.Player.Habilities;
using UnityEngine;
namespace MetroidDX.Player
{
    public class PlayerKnockBack : MonoBehaviour
    {
        #region Properties
        [SerializeField] PlayerHealth health;
        [SerializeField] float knockBackPowUp, knockBackPowHor;
        private float dir;
        PlayerController player;
        JumpController jumpController;
        AudioSource audioSource;
        #endregion
        #region Unity Methods
        private void Start()
        {
            audioSource = GetComponentInParent<AudioSource>();
            player = GetComponentInParent<PlayerController>();
            jumpController = GetComponentInParent<JumpController>();
        }
        #endregion
        #region Private Methods

        public void HitPlayer(int damage, float xPosition, bool fromProjectil = true)
        {
            if (jumpController.screwAttack && !fromProjectil)
                return;

            if (!health.invulnerable)
                Hitted(transform.position.x, xPosition, damage);
        }
        /// <summary>
        /// Set the direction of the player knock back depending of player position in X axis and
        /// the collision position in X axis, at any animation state except balled.
        /// </summary>
        /// <param name="myXPosition">player X position</param>
        /// <param name="collisionX">collision X position</param>
        private void Hitted(float myXPosition, float collisionX, int damage)
        {
            audioSource.Stop();
            health.AddDamage(damage);

            if (collisionX >= myXPosition)
            {
                dir = -1;
                player.leftLook = false;
                player.OnLeft(false);
            }
            else
            {
                player.leftLook = true;
                player.OnLeft(true);
                dir = 1;
            }
            PlayerEvents.current.ResetController();
            player.SetDamageState(new Vector2(dir * knockBackPowHor, knockBackPowUp));
        }
        #endregion
    }
}