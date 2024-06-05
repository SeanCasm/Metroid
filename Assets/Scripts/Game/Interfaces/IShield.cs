using MetroidDX.Game.Weapon;

public interface IShield
{
    void OnHit(int damage);
    bool CheckRejection(WeaponBase projectil);
}