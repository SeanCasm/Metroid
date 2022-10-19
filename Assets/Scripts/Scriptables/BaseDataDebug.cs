using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player.Gun;
using MetroidDX.Player.Inventory;
using UnityEngine;
namespace MetroidDX.Data
{

    [CreateAssetMenu(fileName = "new BaseDataDebug", menuName = "ScriptableObjects/Player/BaseDataDebug")]
    public class BaseDataDebug : BaseData
    {
        public override void SetInventoryData(PlayerInventory inventory)
        {

            for (int i = 0; i < 11; i++)
            {
                inventory.AddToItems(i, true);
                inventory.bUtilities.SetButton(i, true);
            }
            inventory.transform.position = spawn;
            inventory.SetSuit();
        }
        public override void SetHandCannon(HandCannon gun)
        {
            for (int i = 0; i < 4; i++)
            {
                gun.limitedAmmo.Add(0, new LimitedAmmo(false, i, beams.limitedAmmo[i], missileAmmo, missileAmmo));
            }
        }
    }
}
