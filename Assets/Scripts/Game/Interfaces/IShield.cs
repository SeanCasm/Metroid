using MetroidDX.Player.Weapon;

public interface IShield
{
    void OnHit(float damage);
    bool CheckRejection(Projectil projectil);
}