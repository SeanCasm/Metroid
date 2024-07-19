
using System;

namespace MetroidDX.Player.Weapon
{
    public class Projectil : Weapon, ISlowable
    {

        float slow = 1;
        protected bool isAffectedUnderwater = true;
        protected Action<bool> onWaterInteraction;
        public bool SlowUnderwater
        {
            get
            {
                return isAffectedUnderwater;
            }
            set
            {
                isAffectedUnderwater = !value;
                onWaterInteraction?.Invoke(isAffectedUnderwater);
                if (!isAffectedUnderwater)
                {
                    onWaterInteraction = null;
                    this.slow = 1f;
                }
            }
        }
        public int EnemyBodiesOver { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
        #region Unity methods

        protected void FixedUpdate()
        {
            if (!rejected) rigid.velocity = properties.Speed * slow * Direction;
        }

        protected void OnBecameInvisible()
        {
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
            if (isAffectedUnderwater)
            {
                onWaterInteraction?.Invoke(true);
                slow = newSlow.MovementSlow;
            }
        }

        public void RevokeSlow(SlowData slow)
        {
            onWaterInteraction?.Invoke(false);
            this.slow = 1f;
        }
    }
}