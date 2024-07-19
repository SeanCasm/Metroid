using System;

namespace MetroidDX.Player.Weapon
{
    public class Projectil : Weapon, ISlowable
    {

        float slow = 1;
        protected Action<bool> underwaterAction;
        public int EnemyBodiesOver { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
        protected bool isUnderwater = false;
        #region Unity methods

        protected void FixedUpdate()
        {
            if (!rejected) rigid.velocity = properties.Speed * slow * Direction;
        }

        protected void OnBecameInvisible()
        {
            isVisible = false;
            if (!collided) BackToGun();
        }
        #endregion
        public override void Reject()
        {
            base.Reject();
            BackToGun();
        }

        public void ApplySlow(SlowData newSlow)
        {
            isUnderwater = true;
            if (!HandCannon.HasAquaPiercer)
            {
                underwaterAction?.Invoke(true);
                slow = newSlow.MovementSlow;
            }
        }

        public void RevokeSlow(SlowData slow)
        {
            isUnderwater = false;
            underwaterAction?.Invoke(false);
            this.slow = 1f;
        }
    }
}