using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class DessgeegaAI : Jumper
    {
        private void Update()
        {
            if (jumpState == JumpState.Falling)
                base.CheckGround();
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
                    isGrounded = false;
                    Anim.SetTrigger("Jump");
                }
                yield return new WaitForSeconds(idleAfterJump);
            }
        }
    }
}