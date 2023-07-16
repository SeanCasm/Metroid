using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using MetroidDX.Player.Gun;
using MetroidDX.Player.Health;
using MetroidDX.Player.Inventory;
using UnityEngine;

namespace MetroidDX.Data
{
    [CreateAssetMenu(fileName = "new BaseData", menuName = "ScriptableObjects/Player/BaseData")]
    public class BaseData : ScriptableObject
    {
        [Header("Player inventory")]
        public int missileAmmo = 15;
        public int superMissileAmmo = 0, superBombAmmo = 0;
        public int stickyBombAmmo = 0;
        public ItemInfo[] itemInfo;
        [Header("Player health")]
        public int health = 99;
        public int energyTanks;
        public virtual void SetInventoryData(PlayerInventory inventory)
        {
            foreach (var item in itemInfo)
                inventory.AddItem(item.id, true);
        }
        public virtual void SetHandCannon(HandCannon gun)
        {
            if (missileAmmo > 0)
                gun.AddNewLimitedAmmo(0, missileAmmo);
            if (superMissileAmmo > 0)
                gun.AddNewLimitedAmmo(1, superMissileAmmo);
            if (superBombAmmo > 0)
                gun.AddNewLimitedAmmo(2, superBombAmmo);
            if (stickyBombAmmo > 0)
                gun.AddNewLimitedAmmo(3, stickyBombAmmo);

        }

        public virtual void SetHealthData(PlayerHealth playerHealth)
        {
            playerHealth.MyHealth = health;
            playerHealth.maxHealth = health;
            playerHealth.FillHealth(energyTanks);
        }
    }
}

