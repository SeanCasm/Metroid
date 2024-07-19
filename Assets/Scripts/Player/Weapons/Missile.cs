using System.Collections;
using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class Missile : Projectil, IRejectable, IEnemyStunner
    {
        protected override void OnEnable()
        {
            base.OnEnable();
            onWaterInteraction = StartGravityForce;
        }
        protected override void BackToGun()
        {
            base.ResetSpeed();
            base.BackToGun();
        }
        void StartGravityForce(bool applyGravity)
        {
            if (applyGravity && gameObject.activeSelf)
                StartCoroutine(nameof(SetGravity));
            else
                StopCoroutine(nameof(SetGravity));
        }
        IEnumerator SetGravity()
        {
            float timeElapsed = 0;
            float time = 2;
            Vector2 initialDirection = Direction;
            Vector2 targetDirection = Vector2.down;
            while (timeElapsed < time)
            {
                Vector2 newDirection = Vector2.Lerp(initialDirection, targetDirection, timeElapsed / time);

                Direction = newDirection;
                yield return null;
                timeElapsed += Time.deltaTime;
            }
            Direction = Vector2.down;
        }
        public int Stun()
        {
            return 2;
        }
    }
}
