using MetroidDX.Game.Weapon;
using MetroidDX.Player.Weapon;

public interface IShield
{
    void OnHit(int damage);
    bool CheckRejection(Weapon projectil);
}