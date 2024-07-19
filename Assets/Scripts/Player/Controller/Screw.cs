using MetroidDX.Enemies;
using MetroidDX.Game.Scenario;
using UnityEngine;

namespace MetroidDX.Player.Habilities
{
    public class Screw : Jump
    {
        [SerializeField] PlayerPowerState powerState;
        void OnDisable() => powerState.currentPower = PowerState.None;
        private void OnCollisionEnter2D(Collision2D col)
        {
            if (jumpController.IsScrewLocked)
                return;
            if (powerState.currentPower != PowerState.ScrewAttack)
                return;
            if (col.collider.CompareTag(Utilities.enemyTag))
            {
                EnemyHealth enemy = col.collider.GetComponent<EnemyHealth>();
                if (enemy.inv.screw)
                    return;

                enemy.Take(999);
                base.StartCooldown();
            }
            else if (col.collider.CompareTag(Utilities.crumbleTag) && col.collider.TryGetComponent(out ScrewBlock block))
            {
                block.Break();
            }
        }
        protected override void OnCooldownCompleted()
        {
            jumpController.IsScrewLocked = false;
        }
        protected override void OnCooldownStart()
        {
            jumpController.IsScrewLocked = true;
            powerState.currentPower = PowerState.None;
        }
    }
}