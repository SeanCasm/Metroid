using MetroidDX.Enemies;
using MetroidDX.Game.Scenario;
using MetroidDX.Player;
using UnityEngine;

namespace MetroidDX.Game.Interactable
{
    public class LaserHit : MonoBehaviour
    {
        [SerializeField] int damage;
        [SerializeField] Laser laser;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                PlayerKnockBack playerKnockBack = other.GetComponent<PlayerKnockBack>();
                playerKnockBack.TryHitPlayer(damage, transform.position.x);
            }
            else if (other.CompareTag("Enemy"))
            {
                var health = other.GetComponent<EnemyHealth>();
                if (!health.inv.laser)
                    health.Take(damage);
            }
            else if (other.CompareTag("Suelo"))
            {
                bool IsPlatform = other.TryGetComponent(out Platform platform);
                if (IsPlatform)
                    laser.RecalculateLaserDistance(other.ClosestPoint(laser.CurrentPos));
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Suelo"))
            {
                bool IsPlatform = other.TryGetComponent(out Platform platform);
                if (IsPlatform)
                    laser.CalculateLaserDistance();
            }
        }
    }
}
