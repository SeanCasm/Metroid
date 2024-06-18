
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class ViolaAI : EnemyBase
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
            Vector2 originPoint = new(groundDistance, groundDistance / 2);
            RaycastHit2D hit = GetRaycastHit(originPoint);

            if (hit.collider != null && CurrentSpeed != 0)
                ChangeDirection(hit.normal);
        }
        protected void FixedUpdate()
        {
            base.SetVelocity(direction * CurrentSpeed);
        }
        protected virtual RaycastHit2D GetRaycastHit(Vector2 originPoint)
        {
            RaycastHit2D r = Physics2D.BoxCast(transform.position,
                originPoint,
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