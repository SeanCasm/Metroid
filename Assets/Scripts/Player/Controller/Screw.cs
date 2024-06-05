using MetroidDX.Enemies;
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
            if (col.CompareTag("Enemy") && powerState.currentPower == PowerState.ScrewAttack)
            {
                EnemyHealth enemy = col.GetComponent<EnemyHealth>();
                if (enemy.inv.screw)
                    return;

                enemy.Take(999);
                base.StartCooldown();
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