using System.Collections;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class GlimerAI : Jumper
    {
        [SerializeField] Pool pool;
        private new void Update()
        {

            base.Update();

            if (pDetect.IsDetected && base.isGrounded)
            {
                if (pDetect.Player.transform.position.x < transform.position.x && facingRight)
                    base.Flip();
                else if (pDetect.Player.transform.position.x > transform.position.x && !facingRight)
                    base.Flip();
            }

            if (pDetect.IsDetected && base.isGrounded && jumpState == JumpState.Falling)
                Attack();

            base.CheckWall();
            if (jumpState == JumpState.Jumping && elapsedTime >= .3f)
            {
                StopJump();
                elapsedTime = 0;
            }
        }
        private void Attack()
        {
            pool.EnableShootpointsNextPoolObject();
        }
        protected override void Jump()
        {
            jumpState = JumpState.Prepared;
            JumpAnimation();
        }
    }
}