using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using UnityEngine;
public interface IDataLoader
{
    void LoadDefaultData(BaseData baseData);
}
public interface IPooleable
{
    Transform parent { get; set; }
}
public interface IBossFreezeable
{

}
public interface IFreezeUndamageable
{

}
public interface IFulleable
{
    void SetFullCapacity();
}
public interface IBeamsInvulnerable
{

    bool InvMissiles { get; }
    bool InvSuperMissiles { get; }
    bool InvBeams { get; }
}
public interface IPlayerWeapon
{
    int weaponTier { get; }

}
public interface IDrop
{

}
public interface IRejectable
{
    void Reject();
}
public interface ICollecteable
{
}