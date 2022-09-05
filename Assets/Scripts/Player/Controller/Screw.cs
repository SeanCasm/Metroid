using System.Collections;
using System.Collections.Generic;
using MetroidDX.Enemy;
using UnityEngine;
namespace MetroidDX.Player.Mechanincs
{
    public class Screw : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Enemy"))
            {
                EnemyHealth enemy = col.GetComponent<EnemyHealth>();
                enemy.AddDamage(999);
            }
        }
    }
}

