using System;
using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.Map;
using MetroidDX.Player.Gun;
using MetroidDX.Player.Health;
using MetroidDX.Player.Inventory;
using System.Linq;
using UnityEngine;

namespace MetroidDX.Data
{
    [System.Serializable]
    public class GameData
    {
        public int totalETanks, currentETanks, health;
        public float[] position = new float[2];
        public string actualRoom;
        public List<int> reserve = new List<int>();
        public Dictionary<int, (int, int)> ammoMunition = new Dictionary<int, (int, int)>();//id and (max,actual) munition
        public List<(int id, bool selected)> items = new List<(int id, bool selected)>();
        public List<int> allBosses = new List<int>();
        public List<int> allGadora = new List<int>();
        public List<int> mapTerminals = new List<int>();
        public List<(string, int, bool, bool, int, int, string[])> tileInfo { get; set; } = new List<(string, int, bool, bool, int, int, string[])>();
        public List<int> doorsUnlocked = new List<int>();
        public string timeString;
        public float time;
        public GameData(PlayerInventory inventory, PlayerHealth energy, GameMapData map, float[] pos, HandCannon gun)
        {
            GameSessionData gameDataContainer = GameSessionData.instance;
            actualRoom = DataHandler.sectorName;

            ammoMunition = gun.limitedAmmo.ToDictionary(
                p => p.Key,
                p => (p.Value.maxAmmo, p.Value.actualAmmo)
            );

            tileInfo = map.tiles
            .Select(item => item.DataToTuple())
            .ToList();

            timeString = TimeCounter.instance.TimeArrayIntToString();
            time = TimeCounter.instance.time;

            reserve = new List<int>(inventory.reserveIdentifiers);
            SelectItemsData(inventory);
            totalETanks = energy.eTanks;
            currentETanks = energy.currentETanks;
            health = energy.MyHealth;

            allGadora = new List<int>(gameDataContainer.gadora);
            allBosses = new List<int>(gameDataContainer.bosess);
            doorsUnlocked = new List<int>(gameDataContainer.doors);

            position = pos;

            mapTerminals = new List<int>(gameDataContainer.mapTerminals);
        }
        void SelectItemsData(PlayerInventory inventory)
        {
            foreach (var element in inventory.playerItems)
            {
                Debug.Log(element.Key);
                Debug.Log(element.Value);
                this.items.Add((element.Key, element.Value));
            }
        }
    }
}