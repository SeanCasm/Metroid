using UnityEngine;
namespace MetroidDX.Enemies
{
    public class RipperAI : EnemyBase
    {
        [SerializeField] float wallAware = 0.5f;
        [SerializeField] LayerMask groundLayer;
        [SerializeField] EnemyHealth health;
        private bool facingRight;
        Vector2 direction;
        private void Start()
        {
            facingRight = transform.localScale.x > 0;
            direction = facingRight ? Vector2.right : Vector2.left;
            CurrentSpeed = speed;
        }
        void Update()
        {
            if (Physics2D.Raycast(transform.position, direction, wallAware, groundLayer))
                Flip();
        }
        void FixedUpdate()
        {
            base.SetVelocity(new Vector2(CurrentSpeed, 0));
        }
        void Flip()
        {
            facingRight = !facingRight;
            float localScaleX = transform.localScale.x;
            localScaleX *= -1f;
            CurrentSpeed = speed * localScaleX;
            direction = Vector2.one * localScaleX;
            transform.localScale = new Vector2(localScaleX, transform.localScale.y);
        }
    }
}
