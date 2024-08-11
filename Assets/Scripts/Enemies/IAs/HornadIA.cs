using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class HornadIA : Jumper
    {
        [SerializeField] Pool pool;
        protected new void Start()
        {
            base.Start();
            transform.eulerAngles = facingRight ? Vector2.zero : Vector2.up * 180;
        }
        new void Update()
        {
            base.CheckWall();
            if (pDetect.IsDetected && isGrounded)
            {
                elapsedTime = 0;
                jumpState = JumpState.None;
            }
            else
            {
                base.JumpHandler();
            }
            if (pDetect.IsDetected && base.isGrounded && jumpState == JumpState.None)
            {
                var playerPosition = pDetect.GetPlayerTransformCenter();
                if (playerPosition.x < transform.position.x && facingRight)
                    Flip();
                else if (playerPosition.x > transform.position.x && !facingRight)
                    Flip();
            }
        }
        protected new void LateUpdate()
        {
            base.LateUpdate();
            Anim.SetBool("Attack", pDetect.IsDetected);
        }
        protected override void Flip()
        {
            base.Flip();
            transform.eulerAngles = facingRight ? new Vector2(0, 0) : new Vector2(0, 180);
        }

        public void Shoot()
        {
            pool.EnableNextPoolObject(pDetect.PlayerDirection(pool.ShootPoint[0].position));
        }
    }
}