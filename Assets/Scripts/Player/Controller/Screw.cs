using MetroidDX.Enemies;
using MetroidDX.Game.Scenario;
using UnityEngine;

namespace MetroidDX.Player.Habilities
{
    public class Screw : Jump
    {
        [SerializeField] PlayerPowerState powerState;
        void OnDisable() => powerState.currentPower = PowerState.None;
        private void OnTriggerEnter2D(Collider2D col)
        {
            if (jumpController.IsScrewLocked)
                return;
            if (powerState.currentPower != PowerState.ScrewAttack)
                return;
            if (col.CompareTag(Utilities.enemyTag))
            {
                EnemyHealth enemy = col.GetComponent<EnemyHealth>();
                if (enemy.inv.screw)
                    return;

                enemy.Take(999);
                base.StartCooldown();
            }
            else if (col.CompareTag(Utilities.crumbleTag) && col.transform.parent.TryGetComponent(out ScrewBlock block))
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
            powerState.GetOutScrewAttack();
        }
    }
}