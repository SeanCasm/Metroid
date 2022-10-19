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
        [Header("Player health")]
        public int health = 99;
        public int energyTanks;
        [Header("Misc")]
        public Vector3 spawn;
        public float jumpForce, jumpForceUp;
        public Beams beams;
        public virtual void SetInventoryData(PlayerInventory inventory)
        {
            inventory.AddToItems(4, true);//add the morfball item, initial game item by default.
            inventory.SetSuit();
            inventory.bUtilities.SetButton(4, true);
        }
        public virtual void SetHandCannon(HandCannon gun)
        {
            gun.AddNewLimitedAmmo(0, 15);
            if (superBombAmmo > 0)
                gun.AddNewLimitedAmmo(2, superBombAmmo);
            if (superMissileAmmo > 0)
                gun.AddNewLimitedAmmo(1, superMissileAmmo);
        }

        public virtual void SetHealthData(PlayerHealth playerHealth)
        {
            playerHealth.MyHealth = health;
            playerHealth.eTanks = energyTanks;
            GameEvents.instance.UpdateHealth(health, energyTanks, playerHealth.healthRound);
        }
    }
}

