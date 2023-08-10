using System.Collections;
using System.Collections.Generic;
using MetroidDX.Enemies;
using UnityEngine;
namespace MetroidDX.Player.Habilities
{
    public class Screw : MonoBehaviour
    {
        [SerializeField] PlayerPowerState powerState;
        void OnDisable() => powerState.currentPower = PowerState.None;
        private void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Enemy") && powerState.currentPower == PowerState.ScrewAttack)
            {
                EnemyHealth enemy = col.GetComponent<EnemyHealth>();
                if (!enemy.inv.screw)
                    enemy.Take(999);
            }
        }
    }
}

