namespace MetroidDX.Enemies.AI
{
    public class DessgeegaAI : Jumper
    {
        private new void Update()
        {

            base.Update();
            if (pDetect.IsDetected && base.isGrounded && jumpState == JumpState.None)
            {
                if (pDetect.Player.transform.position.x < transform.position.x && facingRight)
                    base.Flip();
                else if (pDetect.Player.transform.position.x > transform.position.x && !facingRight)
                    base.Flip();
            }


            base.CheckWall();
        }
        void LateUpdate()
        {
            Anim.SetBool("isGrounded", base.isGrounded && jumpState == JumpState.None);
        }
        protected override void Jump()
        {
            jumpState = JumpState.Prepared;
            Anim.SetTrigger("Jump");
        }
    }
}