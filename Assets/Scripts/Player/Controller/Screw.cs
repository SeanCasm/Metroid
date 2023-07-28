using System.Collections;
using System.Collections.Generic;
using MetroidDX.Enemies;
using UnityEngine;
namespace MetroidDX.Player.Habilities
{
    public class Screw : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Enemy") && enabled)
            {
                EnemyHealth enemy = col.GetComponent<EnemyHealth>();
                enemy.Take(999);
            }
        }
    }
}

