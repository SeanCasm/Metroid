using MetroidDX.Player;
using MetroidDX.Scriptables;
using UnityEngine;
namespace MetroidDX.Game
{
    public class Explosion : MonoBehaviour, IFreezingEmitter
    {
        [SerializeField] GameObject freezedEffect;
        [SerializeField] int damage;
        [SerializeField] bool freeze;
        public void ConfigBeforeEnable(ExplosionConfig config)
        {
            transform.localScale = Vector2.one * config.scale;
            damage = config.damage;
            freeze = config.applyFreezeEffects;
            gameObject.SetActive(true);
        }
        void OnTriggerEnter2D(Collider2D other)
        {
            if (damage < 0)
                return;
            if (freeze)
            {
                if (other.CompareTag("Enemy"))
                {
                    if (other.TryGetComponent<IFreezeable>(out var freeze))
                    {
                        bool effectApplied = TryFreeze(freeze);
                    }
                }
                else
                if (other.CompareTag("Player"))
                {
                    var iFreezeable = other.GetComponentInParent<IFreezeable>();
                    if (iFreezeable != null)
                    {
                        bool effectApplied = TryFreeze(iFreezeable);
                    }
                }
                return;
            }

            if (other.CompareTag("Enemy"))
            {
                other.TryGetComponent(out Health health);
                health?.Take(damage);

            }
            else if (other.CompareTag("Player"))
                other.GetComponent<PlayerKnockBack>().TryHitPlayer(damage, transform.position.x);

        }
        void DestroyPrefab()
        {
            Destroy(gameObject);
        }

        public bool TryFreeze(IFreezeable freeze)
        {
            bool effectApplied = freeze.FreezeMe(damage);
            if (effectApplied)
                InstantiateSoundEffect();
            return effectApplied;
        }

        public void InstantiateSoundEffect()
        {
            Instantiate(freezedEffect);
        }
    }
}
