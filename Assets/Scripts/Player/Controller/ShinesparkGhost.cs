using System.Collections.Generic;
using MetroidDX.Enemies;
using MetroidDX.Game.Scenario;
using UnityEngine;
namespace MetroidDX.Player
{
    public class ShinesparkGhost : MonoBehaviour
    {
        void OnTriggerEnter2D(Collider2D other)
        {
            SpeedBlock speedBlock;
            other.gameObject.TryGetComponent<SpeedBlock>(out speedBlock);
            if (other.CompareTag("Enemy"))
            {
                EnemyHealth enemy = other.gameObject.GetComponent<EnemyHealth>();
                if (!enemy.inv.shinespark)
                    enemy.Take(999);
            }
            else if (speedBlock != null)
                speedBlock.DestroyAfterCollision();
        }
    }
}