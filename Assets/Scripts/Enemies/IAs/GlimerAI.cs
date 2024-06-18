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

            if (base.isGrounded && jumpState == JumpState.Falling)
                Attack();

            if (base.isGrounded)
                jumpState = JumpState.None;

            if (!pDetect.IsDetected && base.isGrounded)
                base.CheckWall();

        }
        private void Attack()
        {
            pool.EnableShootpointsNextPoolObject();
        }
        protected override IEnumerator Jump()
        {
            yield return new WaitForSeconds(idleAfterJump);
            while (true)
            {
                if (firstGround && base.isVisible)
                {
                    jumpState = JumpState.Prepared;
                    yield return new WaitForSeconds(.1f);
                    base.JumpAnimation();
                    yield return new WaitForSeconds(.1f);
                    base.StopJump();
                }
                yield return new WaitForSeconds(idleAfterJump);
                base.StopJump();
            }
        }
    }
}