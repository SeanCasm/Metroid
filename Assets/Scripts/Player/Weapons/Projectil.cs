
namespace MetroidDX.Player.Weapon
{
    public class Projectil : Weapon
    {
        #region Unity methods

        protected void FixedUpdate()
        {
            if (!rejected) rigid.velocity = Direction * properties.Speed;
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
    }
}