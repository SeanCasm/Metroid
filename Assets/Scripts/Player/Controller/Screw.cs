using System.Collections;
using System.Collections.Generic;
using MetroidDX.Enemy;
using UnityEngine;
namespace MetroidDX.Player.Habilities
{
    /// <summary>
    /// Player screw attack habilitie, only activated when player is on it
    /// </summary>
    public class Screw : MonoBehaviour
    {
        private void Start()
        {

        }
        private void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Enemy") && enabled)
            {
                EnemyHealth enemy = col.GetComponent<EnemyHealth>();
                enemy.AddDamage(999);
            }
        }
    }
}

