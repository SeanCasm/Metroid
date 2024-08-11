
using System.Collections;
using MetroidDX.Game.Weapon;
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class MultiviolaAI : ViolaAI
    {
        [SerializeField] Pool pool;
        [SerializeField] int attackRounds;
        [SerializeField] int fireballs;
        [SerializeField] float attackCooldown;
        protected new void OnEnable()
        {
            base.OnEnable();
            if (detectPlayer)
                pDetect.OnDetection += Attack;
        }
        private void OnDisable()
        {
            if (detectPlayer)
                pDetect.OnDetection -= Attack;
        }

        private void Attack()
        {
            if (!pDetect.Pause)
            {
                CurrentSpeed = 0;
                base.SetVelocity(Vector2.zero);
                Rigid.velocity = Vector2.zero;
                StartCoroutine(nameof(Shoot));
                pDetect.Pause = true;
            }
        }
        protected override void Update()
        {
            base.Update();
        }
        protected override void ChangeDirection(Vector2 normal)
        {
            base.ChangeDirection(normal);
        }
        private IEnumerator Shoot()
        {
            int count = 0;
            float angle = 0;
            yield return new WaitForSeconds(.5f);
            while (count < attackRounds)
            {
                for (int i = 0; i < fireballs; i++)
                {
                    var p = pool.EnableNextPoolObject();
                    p.transform.eulerAngles = new Vector3(0, 0, angle);
                    WeaponBase fireball = p.GetComponent<WeaponBase>();
                    fireball.Direction = Quaternion.Euler(0, 0, angle) * Vector2.right;
                    angle += 360 / fireballs;
                    yield return new WaitForSeconds(.05f);
                }
                count++;
                base.PlayAttackClip();
                yield return new WaitForSeconds(attackCooldown);
                angle += 15;
            }
            CurrentSpeed = speed;
            yield return new WaitForSeconds(attackCooldown);
            pDetect.Pause = false;
        }
        protected override void OnDeath()
        {
            StopAllCoroutines();
            CurrentSpeed = 0;
            base.SetVelocity(Vector2.zero);
        }
    }
}
