using System;
using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.Map;
using MetroidDX.Player.Gun;
using MetroidDX.Player.Health;
using MetroidDX.Player.Inventory;
using System.Linq;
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
        public List<int> mapTerminals = new List<int>();
        public List<(string, bool, bool,bool, int, int)> tileInfo { get; set; } = new List<(string, bool, bool, bool, int, int)>();
        public List<int> doorsUnlocked = new List<int>();
        public string timeString;
        public float time;
        public bool[] miniMapItem = new bool[40];
        public GameData(PlayerInventory inventory, PlayerHealth energy, GameMapData map, float[] pos, string sectorName, HandCannon gun)
        {
            GameSessionData gameDataContainer = GameSessionData.instance;
            actualRoom = sectorName;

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

            allBosses = new List<int>(gameDataContainer.bosess);
            doorsUnlocked = new List<int>(gameDataContainer.doors);

            position = pos;

            mapTerminals = new List<int>(gameDataContainer.mapTerminals);
        }
        void SelectItemsData(PlayerInventory inventory)
        {
            var items = inventory.playerItems;
            foreach (var element in items)
            {
                this.items.Add((element.Key, element.Value));
            }
        }
    }
}