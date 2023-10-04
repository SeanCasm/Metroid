using MetroidDX.Enemies;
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
                bool exist = other.TryGetComponent(out EnemyHealth enemyHealth);
                if (exist && !enemyHealth.freezed)
                {
                    enemyHealth.Take(spikeDamage);
                }
            }
        }
    }
}