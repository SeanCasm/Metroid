using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class GlimerAI : Jumper
    {
        [SerializeField] Pool pool;
        private new void Start()
        {
            base.Start();
            onFirstGroundTouching = Attack;
        }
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
        }
        private void Attack()
        {
            if (pDetect.IsDetected)
                pool.EnableShootpointsNextPoolObject();
        }
        protected override void Flip()
        {
            base.Flip();
            fallCheckPoint.localPosition *= -1;
        }
    }
}