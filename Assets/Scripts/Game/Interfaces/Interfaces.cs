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