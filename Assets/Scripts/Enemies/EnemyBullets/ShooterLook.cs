namespace MetroidDX.Enemies
{
    public class ShooterLook : Weapon
    {
        new void OnEnable()
        {
            base.OnEnable();
            Direction = transform.right;
        }
    }

}
