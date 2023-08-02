using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Enemies.IA
{
    public class DessgeegaAI : Jumper
    {
        private void Update()
        {
            if (jumpState == JumpState.Falling)
                base.CheckGround();
            if (pDetect.detected && base.isGrounded)
            {
                if (pDetect.player.transform.position.x < transform.position.x && facingRight)
                    base.Flip();
                else if (pDetect.player.transform.position.x > transform.position.x && !facingRight)
                    base.Flip();
            }

            if (base.isGrounded)
                jumpState = JumpState.None;

            if (!pDetect.detected && base.isGrounded)
                base.CheckWall();
        }
        void LateUpdate()
        {
            anim.SetBool("isGrounded", base.isGrounded && jumpState == JumpState.None);
        }
        protected override IEnumerator Jump()
        {
            yield return new WaitForSeconds(idleAfterJump);
            while (true)
            {
                if (isGrounded && base.isVisible)
                {
                    jumpState = JumpState.Prepared;
                    isGrounded = false;
                    anim.SetTrigger("Jump");
                }
                yield return new WaitForSeconds(idleAfterJump);
            }
        }
    }
}