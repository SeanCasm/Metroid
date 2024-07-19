using System.Collections;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class HornadIA : Jumper
    {
        public GameObject bulletPrefab;
        public Transform _firePoint;
        protected new void Start()
        {
            base.Start();
            transform.eulerAngles = facingRight ? new Vector2(0, 0) : new Vector2(0, 180);
        }
        protected new void Update()
        {
            base.Update();
            if (pDetect.IsDetected && base.isGrounded && jumpState == JumpState.None)
            {
                if (pDetect.Player.transform.position.x < transform.position.x && facingRight)
                    Flip();
                else if (pDetect.Player.transform.position.x > transform.position.x && !facingRight)
                    Flip();
            }

            base.CheckWall();
        }
        protected void LateUpdate()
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
        protected override void Jump()
        {
            jumpState = JumpState.Prepared;
            Anim.SetTrigger("Jump");
        }
    }
}