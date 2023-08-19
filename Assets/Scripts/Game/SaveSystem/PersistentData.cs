using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.Map;
using MetroidDX.Player.Health;
using MetroidDX.Player;
using System.Linq;

namespace MetroidDX.Data
{
    [System.Serializable]
    public class PersistentData
    {
        public int totalETanks, currentETanks, health;
        public int eReserves, eMaxReserves;
        public int mReserves, mMaxReserves;
        public int sReserves, sMaxReserves;
        public float[] position = new float[2];
        public string actualRoom;
        public List<int> reserve = new();
        public List<int> tasks = new();
        public Dictionary<int, (int max, int actual)> ammunition = new();
        public List<(int id, bool selected)> items = new();
        public List<int> bossesList = new();
        public List<int> gadorasList = new();
        public List<int> mapTerminals = new();
        public List<int> cinematics = new();
        public List<(string, int, bool, bool, int, int, string[])> tileInfo = new();
        public List<int> doorsUnlocked = new();
        public string timeString;
        public float time;
        public PersistentData(PlayerInventory inventory, PlayerHealth health, GameMapData map, HandCannon gun)
        {
            actualRoom = RuntimeData.instance.scenario.prefabName;

            ammunition = gun.limitedAmmo.ToDictionary(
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
            totalETanks = health.eTanks;
            currentETanks = health.currentETanks;
            this.health = health.MyHealth;
            eReserves = health.eReserves;
            eMaxReserves = health.eMaxReserves;

            mReserves = gun.limitedAmmo[0].actualReserve;
            mMaxReserves = gun.limitedAmmo[0].maxReserve;
            sReserves = gun.limitedAmmo[1].actualReserve;
            sMaxReserves = gun.limitedAmmo[1].maxReserve;

            gadorasList = new List<int>(RuntimeData.instance.gadora);
            bossesList = new List<int>(RuntimeData.instance.bosess);
            doorsUnlocked = new List<int>(RuntimeData.instance.doors);

            position = RuntimeData.instance.position;

            mapTerminals = new List<int>(RuntimeData.instance.mapTerminals);
        }
        void SelectItemsData(PlayerInventory inventory)
        {
            foreach (var element in inventory.playerItems)
            {
                this.items.Add((element.Key, element.Value));
            }
        }
    }
}