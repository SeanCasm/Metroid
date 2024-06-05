using MetroidDX.Player;
using MetroidDX.Scriptables;
using UnityEngine;
namespace MetroidDX.Game
{
    public class Explosion : MonoBehaviour
    {
        private string[] interactions;
        private int damage;
        public void ConfigBeforeEnable(ExplosionConfig config)
        {
            transform.localScale = Vector2.one * config.scale;
            interactions = config.interactionTags;
            damage = config.damage;
            gameObject.SetActive(true);
        }
        void OnTriggerEnter2D(Collider2D other)
        {
            if (damage > 0)
                for (int i = 0; i < interactions.Length; i++)
                {
                    if (other.CompareTag(interactions[i]))
                    {
                        if (other.tag == "Enemy")
                        {
                            other.TryGetComponent(out Health health);
                            health?.Take(damage);
                        }
                        else if (other.tag == "Player")
                            other.GetComponent<PlayerKnockBack>().TryHitPlayer(damage, transform.position.x);
                    }
                }
        }
        void DestroyPrefab()
        {
            Destroy(gameObject);
        }
    }
}
