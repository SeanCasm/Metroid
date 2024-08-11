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
            base.JumpHandler();
        }
        private void Attack()
        {
            if (pDetect.IsDetected)
                pool.EnableShootpointsNextPoolObject();
        }
        protected override void Flip()
        {
            base.Flip();
        }
    }
}