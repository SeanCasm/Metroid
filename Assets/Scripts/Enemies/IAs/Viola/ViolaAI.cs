
using MetroidDX.Player;
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class ViolaAI : EnemyBase<PlayerDetector>
    {
        [SerializeField] protected float groundDistance = .08f;
        [SerializeField] float wallEdgesOffset;
        [SerializeField] protected Vector2 direction = Vector2.one;
        Collider2D groundCollider;
        protected GroundCheck groundCheck = null;
        protected override void Awake()
        {
            base.Awake();
            groundCollider = GetComponent<Collider2D>();
            groundCheck = new(groundCollider, groundDistance, wallEdgesOffset, 0);
            CurrentSpeed = speed;
        }
        protected virtual void Update()
        {
            var d = Vector2.right * Mathf.Sign(direction.x);
            var (hasWallInFront, normal) = groundCheck.HasWallInFront(d);

            if (hasWallInFront && CurrentSpeed != 0)
                ChangeDirection(normal);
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