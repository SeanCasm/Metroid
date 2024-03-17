using System.Collections;
using UnityEngine;

namespace MetroidDX.Enemies.IA
{
    public class EvirVariantAI : Evir
    {
        protected override void Update()
        {
            base.Update();
            currentSpeed = pDetect.detector ? 0 : speed;
        }
        public override void Animation_Shoot()
        {
            StartCoroutine(nameof(ShootBurst));
        }
        private void Animation_IdleCooldown()
        {
            anim.SetBool("Attack", false);
            Invoke(nameof(StartAttackAgain), 2);
        }
        private void StartAttackAgain()
        {
            anim.SetBool("Attack", true);
        }
        IEnumerator ShootBurst()
        {
            int count = 3;
            while (count > 0)
            {
                bulletsPool.ActiveNextPoolObject();
                yield return new WaitForSeconds(.25f);
                count--;
            }
        }
    }
}