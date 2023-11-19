using MetroidDX.Enemies;
using MetroidDX.Game.Scenario;
using MetroidDX.Player;
using UnityEngine;

namespace MetroidDX.Game.Interactable
{
    public class LaserHit : MonoBehaviour
    {
        [SerializeField] int damage;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                PlayerKnockBack playerKnockBack = other.GetComponent<PlayerKnockBack>();
                playerKnockBack.TryHitPlayer(damage, transform.position.x, 1);
            }
            else if (other.CompareTag("Enemy"))
            {
                var health = other.GetComponent<EnemyHealth>();
                if (!health.inv.laser)
                    health.Take(damage);
            }
        }
    }
}
