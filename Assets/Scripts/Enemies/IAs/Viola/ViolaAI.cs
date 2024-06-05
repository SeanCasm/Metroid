
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class ViolaAI : EnemyBase
    {
        [SerializeField] protected LayerMask groundLayer;
        [SerializeField] protected float groundDistance = .08f;
        [SerializeField] protected Vector2 direction = Vector2.one;
        protected new void Awake()
        {
            base.Awake();
            CurrentSpeed = speed;
        }
        protected virtual void OnEnable()
        {
            base.OnEnable();
        }
        protected void OnDisable()
        {
        }
        protected virtual void Update()
        {
            Vector2 size = new(groundDistance, groundDistance / 2);
            RaycastHit2D r = Physics2D.BoxCast(transform.position,
                size,
                0,
                transform.right,
                0,
                groundLayer
            );
            if (r.collider != null && CurrentSpeed != 0)
                ChangeDirection(r.normal);
        }
        protected void FixedUpdate()
        {
            base.SetVelocity(direction * CurrentSpeed);
        }
        protected virtual void ChangeDirection(Vector2 normal)
        {
            Stop();
            direction = Vector2.Reflect(direction, normal);
            CurrentSpeed = speed;
        }
        protected void Stop()
        {
            CurrentSpeed = 0;
            Rigid.velocity = Vector2.zero;
        }
    }
}