using System.Collections;
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class EvirVariantAI : Evir
    {
        protected override void Update()
        {
            base.Update();
            CurrentSpeed = pDetect.IsDetected ? 0 : speed;
        }
        public override void Animation_Shoot()
        {
            StartCoroutine(nameof(ShootBurst));
        }
        private void Animation_IdleCooldown()
        {
            Anim.SetBool("Attack", false);
            Invoke(nameof(StartAttackAgain), 2);
        }
        private void StartAttackAgain()
        {
            Anim.SetBool("Attack", true);
        }
        protected override void OnPlayerExit()
        {
            base.OnPlayerExit();
            CancelInvoke(nameof(StartAttackAgain));
            StopCoroutine(nameof(ShootBurst));
        }
        IEnumerator ShootBurst()
        {
            int count = 3;
            Vector2 direction = pDetect.PlayerDirection(bulletsPool.ShootPoint[0].position);
            bulletsPool.EnableNextPoolObject(direction);
            while (count > 0)
            {
                bulletsPool.EnableNextPoolObject(direction);
                yield return new WaitForSeconds(.25f);
                count--;
            }
        }
    }
}