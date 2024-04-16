using UnityEngine;
namespace MetroidDX.Enemies
{
    public class RipperAI : EnemyBase
    {
        [SerializeField] float wallAware = 0.5f;
        [SerializeField] LayerMask groundLayer;
        Vector2 direction;
        private void Start()
        {
            direction = transform.localScale.x > 0 ? Vector2.right : Vector2.left;
            CurrentSpeed = speed;
        }
        void Update()
        {
            var rayHit = Physics2D.Raycast(transform.position, direction, wallAware, groundLayer);
            if (rayHit.collider != null)
                Flip();
        }
        void FixedUpdate()
        {
            base.SetVelocity(new Vector2(CurrentSpeed, 0));
        }
        void Flip()
        {
            float localScaleX = transform.localScale.x;
            localScaleX *= -1f;
            CurrentSpeed = speed * localScaleX;
            direction = new(localScaleX, 0);
            transform.localScale = new Vector2(localScaleX, transform.localScale.y);
        }
    }
}
