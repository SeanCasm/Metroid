
namespace MetroidDX.Player.Weapon
{
    public class Projectil : Weapon
    {
        #region Unity methods
        protected new void OnEnable()
        {
            base.OnEnable();
            collided = false;
            Invoke(nameof(BackToGun), Lifetime);
            ConfigParent();
            Direction = transform.right;
        }
        protected void FixedUpdate()
        {
            if (!rejected) rigid.velocity = Direction * properties.Speed;
        }
        protected void ConfigParent()
        {
            if (parent != null)
                transform.eulerAngles = parent.eulerAngles;
            transform.SetParent(null);
        }
        protected override void BackToGun()
        {
            collided = true;
            base.BackToGun();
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