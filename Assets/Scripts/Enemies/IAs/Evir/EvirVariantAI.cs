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
            while (count > 0)
            {
                bulletsPool.EnableNextPoolObject();
                yield return new WaitForSeconds(.25f);
                count--;
            }
        }
    }
}