
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class ViolaAI : EnemyBase<PlayerDetector>
    {
        [SerializeField] protected LayerMask groundLayer;
        [SerializeField] protected float groundDistance = .08f;
        [SerializeField] protected Vector2 direction = Vector2.one;
        protected override void Awake()
        {
            base.Awake();
            CurrentSpeed = speed;
        }
        protected virtual void Update()
        {

            RaycastHit2D hit = GetRaycastHit(transform.position);

            if (hit.collider != null && CurrentSpeed != 0)
                ChangeDirection(hit.normal);
        }
        protected void FixedUpdate()
        {
            base.SetVelocity(direction * CurrentSpeed);
        }
        protected virtual RaycastHit2D GetRaycastHit(Vector2 origin)
        {
            Vector2 size = Vector2.one * groundDistance;
            RaycastHit2D r = Physics2D.BoxCast(origin,
                size,
                0,
                transform.right,
                0,
                groundLayer
            );
            return r;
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