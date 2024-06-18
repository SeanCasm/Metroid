using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class HornadIA : Jumper
    {
        public GameObject bulletPrefab;
        public Transform _firePoint;
        private new void Start()
        {
            base.Start();
            transform.eulerAngles = facingRight ? new Vector2(0, 0) : new Vector2(0, 180);
        }
        private new void Update()
        {
            base.Update();
            if (pDetect.IsDetected && base.isGrounded)
            {
                if (pDetect.Player.transform.position.x < transform.position.x && facingRight)
                    Flip();
                else if (pDetect.Player.transform.position.x > transform.position.x && !facingRight)
                    Flip();
            }

            if (base.isGrounded)
                jumpState = JumpState.None;

            if (!pDetect.IsDetected && base.isGrounded)
                base.CheckWall();
        }
        void LateUpdate()
        {
            Anim.SetBool("isGrounded", base.isGrounded && jumpState == JumpState.None);
            Anim.SetBool("Attack", pDetect.IsDetected);
        }
        protected override void Flip()
        {
            base.Flip();
            transform.eulerAngles = facingRight ? new Vector2(0, 0) : new Vector2(0, 180);
        }
        public void Shoot()
        {
            GameObject myBullet = Instantiate(bulletPrefab, _firePoint.position, Quaternion.identity) as GameObject;
            Throw bulletComponent = myBullet.GetComponent<Throw>();
            Vector2 target = new(pDetect.GetPlayerTransformCenter().x, _firePoint.position.y);
            bulletComponent.ThrowPrefab(_firePoint, target);
        }

    }
}
