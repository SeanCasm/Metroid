using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class HornadIA : Jumper
    {
        public GameObject bulletPrefab;
        public Transform _firePoint;
        private
        void Update()
        {
            if (jumpState == JumpState.Falling)
                base.CheckGround();
            if (pDetect.Detected && base.isGrounded)
            {
                if (pDetect.Player.transform.position.x < transform.position.x && facingRight)
                    base.Flip();
                else if (pDetect.Player.transform.position.x > transform.position.x && !facingRight)
                    base.Flip();
            }

            if (base.isGrounded)
                jumpState = JumpState.None;

            if (!pDetect.Detected && base.isGrounded)
                base.CheckWall();
        }
        void LateUpdate()
        {
            anim.SetBool("isGrounded", base.isGrounded && jumpState == JumpState.None);
            anim.SetBool("Attack", pDetect.Detected);
        }

        public void Shoot()
        {
            GameObject myBullet = Instantiate(bulletPrefab, _firePoint.position, Quaternion.identity) as GameObject;
            Throw bulletComponent = myBullet.GetComponent<Throw>();
            bulletComponent.ThrowPrefab(_firePoint, pDetect.GetPlayerTransformCenter());
        }

    }
}
