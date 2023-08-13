using System.Collections;
using MetroidDX.Enemies;
using MetroidDX.Player.Health;
using UnityEngine;
namespace MetroidDX.Player
{
    public class AlphaSuit : MonoBehaviour
    {
        [SerializeField, Range(1, 10)] float spikeDamage = 7.5f;
        public bool isActive { get; set; }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!isActive)
                return;
            if (other.CompareTag("Enemy"))
            {
                EnemyHealth enemyHealth;
                bool exist = other.TryGetComponent<EnemyHealth>(out enemyHealth);
                if (exist && !enemyHealth.freezed)
                {
                    enemyHealth.Take(spikeDamage);
                }
            }
        }
    }
}