using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    /// <summary>
    /// Enemy instantiated in the pool of enemies.
    /// </summary>
    public class AvispaIA : EnemyBase
    {
        public float y { get; set; } = 0;
        new void Awake()
        {
            base.Awake();
        }
        void FixedUpdate()
        {
            Vector2 v = (transform.position.y <= y) ? speed * transform.up : speed * transform.right;
            base.SetVelocity(v);
        }
        new void OnBecameInvisible()
        {
            Destroy(gameObject);
        }
    }
}
