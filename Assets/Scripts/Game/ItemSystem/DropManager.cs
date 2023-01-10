using System;
using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player.Gun;
using MetroidDX.Player.Health;
using MetroidDX.Player.Inventory;
using UnityEngine;
using System.Linq;
namespace MetroidDX.Game.Enemy.Utils
{
    public class DropManager : MonoBehaviour
    {
        public static DropManager instance;
        public GameObject[] ammoDrops, healthDrops;
        public GameObject reloadAll;
        private void Awake()
        {
            instance = this;
        }
        private List<LimitedAmmo> CheckForDrop(HandCannon playerI)
        {
            List<LimitedAmmo> ammoDrop = new List<LimitedAmmo>();
            foreach (var item in playerI.limitedAmmo)
            {
                if (!item.Value.isFullCapacity)
                    ammoDrop.Add(item.Value);
            }
            return ammoDrop;
        }
        private bool CheckForDrop(PlayerHealth playerH)
        {
            if (playerH.CheckCurrentHealth()) return true;
            return false;
        }
        public void TryToDrop(Vector2 position)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            PlayerHealth playerHealth = player.GetComponentInParent<PlayerHealth>();
            HandCannon playerInventory = player.GetComponentInParent<HandCannon>();
            bool health = CheckForDrop(playerHealth);
            int i = UnityEngine.Random.Range(1, 21);
            List<LimitedAmmo> ammo = CheckForDrop(playerInventory);
            int k = -1;
            if (health && ammo.Count > 0) k = UnityEngine.Random.Range(0, 2);
            if ((ammo.Count > 0 && !health) || k == 1)
            {
                int a = UnityEngine.Random.Range(0, ammo.Count);
                Instantiate(ammoDrops[ammo[a].iD], position, Quaternion.identity);

            }
            else if ((health && ammo.Count == 0) || k == 0)
            {
                Instantiate(healthDrops[UnityEngine.Random.Range(0, healthDrops.Length)], position, Quaternion.identity);
            }
        }
    }
}