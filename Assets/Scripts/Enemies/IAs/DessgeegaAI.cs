using System.Collections;
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class DessgeegaAI : Jumper
    {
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

            if (base.isGrounded)
                jumpState = JumpState.None;

            if (!pDetect.IsDetected && base.isGrounded)
                base.CheckWall();
        }
        void LateUpdate()
        {
            Anim.SetBool("isGrounded", base.isGrounded && jumpState == JumpState.None);
        }
        protected override IEnumerator Jump()
        {
            yield return new WaitForSeconds(idleAfterJump);
            while (true)
            {
                if (isGrounded && base.isVisible)
                {
                    jumpState = JumpState.Prepared;
                    Anim.SetTrigger("Jump");
                }
                yield return new WaitForSeconds(idleAfterJump);
            }
        }
    }
}