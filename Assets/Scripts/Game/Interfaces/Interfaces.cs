using MetroidDX.Data;
using MetroidDX.Player.Weapon;
using UnityEngine;
public interface IDataLoader
{
    void LoadDefaultData(BaseData baseData);
}
public interface IPooleable
{
    Transform parent { get; set; }
}
public interface IInteractable
{
    void UpdateStatus();
}
public interface IFullable
{
    void SetFullCapacity();
}
public interface IPlayerWeapon
{
    int weaponTier { get; }
}
public interface IRejectable
{
    void Reject();
}
public interface ICollectable
{
}
public interface ISlowable
{
    void ApplySlow(float newSlow);
    void RevokeSlow();
}

public interface Ix
{
    void InterpolationCompleted();
}
public interface IShield
{
    void OnHit(float damage);
    bool CheckRejection(Projectil projectil);
}