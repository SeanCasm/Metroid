using System.Collections;
using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class Missile : Projectil, IRejectable, IEnemyStunner
    {
        bool isApplyingGravityForce = false;
        protected override void OnEnable()
        {
            base.OnEnable();
            underwaterAction = StartGravityForce;
            if (!HandCannon.HasAquaPiercer && isUnderwater)
                StartGravityForce(true);
        }
        protected override void BackToGun()
        {
            base.ResetSpeed();
            base.BackToGun();
        }
        void StartGravityForce(bool isUnderwater)
        {
            if (gameObject.activeSelf && isUnderwater && !isApplyingGravityForce)
            {
                isApplyingGravityForce = true;
                StartCoroutine(nameof(SetGravity));
            }
            if (!isUnderwater)
            {
                isApplyingGravityForce = false;
                StopCoroutine(nameof(SetGravity));
            }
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
