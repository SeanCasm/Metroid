
using MetroidDX.Game;
using MetroidDX.Scriptables;
using UnityEngine;

namespace MetroidDX.Enemies
{
    public class MechanicHealth : EnemyHealth
    {
        [SerializeField] GameObject explosion;
        [SerializeField] ExplosionConfig explosionConfig;
        protected override void DeathAction()
        {
            GameObject e = Instantiate(explosion, transform.position, Quaternion.identity, null);
            e.GetComponent<Explosion>().ConfigBeforeEnable(explosionConfig);
            base.Drop();
            Destroy(gameObject.GetParent());
        }
    }
}