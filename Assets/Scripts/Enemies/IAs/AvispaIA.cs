using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.IA
{
    /// <summary>
    /// Enemy instantiated in the pool of enemies.
    /// </summary>
    public class AvispaIA : EnemyBase
    {
        public PoolSpawner ePool { get; set; }
        private float direction;
        public float y { get; set; } = 0;
        new void Awake()
        {
            base.Awake();
        }
        new void OnEnable()
        {
            direction = transform.localScale.x;
        }
        void FixedUpdate()
        {
            Vector2 v = (transform.position.y <= y) ? new Vector2(0, speed) : new Vector2(speed * direction, 0);
            base.SetVelocity(v);
        }
        new void OnBecameInvisible()
        {
            gameObject.SetActive(false);
        }
        private void OnDisable()
        {
            transform.localPosition = Vector2.zero;
            direction = 0;
            y = 0;
        }
    }
}
