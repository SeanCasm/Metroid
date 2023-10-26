using System.Collections.Generic;
using MetroidDX.Game.Map;
using MetroidDX.Player.Health;
using MetroidDX.Player;
using System.Linq;
using UnityEngine;

namespace MetroidDX.Data
{
    [System.Serializable]
    public class PersistentData
    {
        public int totalETanks, currentETanks, health, maxHealth;
        public int eReserves, eMaxReserves;
        public int mReserves, mMaxReserves;
        public int sReserves, sMaxReserves;
        public float[] position = new float[2];
        public string actualRoom;
        public List<int> reserves = new();
        public List<int> tasks = new();
        public Dictionary<int, (int max, int actual)> ammunition = new();
        public Dictionary<int, bool> items = new();
        public Dictionary<int, bool> interactableObjects = new();
        public List<int> bossesList = new();
        public List<int> enemiesList = new();
        public List<int> mapTerminals = new();
        public List<(string, int, bool, bool, int, int, List<(string side, DoorType doorType)> doors)> tileInfo = new();
        public List<int> doorsUnlocked = new();
        public string timeString;
        public float time;
        public bool IsFinalMission;
        public PersistentData(PlayerInventory inventory, PlayerHealth health, GameMapData map, HandCannon gun)
        {
            IsFinalMission = RuntimeData.instance.IsFinalMissionCompleted;

            actualRoom = RuntimeData.instance.Scenario.prefabPath;

            ammunition = gun.limitedAmmo.ToDictionary(
                p => p.Key,
                p => (p.Value.maxAmmo, p.Value.actualAmmo)
            );
            tileInfo = map.tiles
            .Select(item => item.DataToTuple())
            .ToList();

            timeString = TimeCounter.instance.TimeArrayIntToString();
            time = TimeCounter.instance.time;

            reserves = new(inventory.reserveIdentifiers);
            items = inventory.playerItems;
            totalETanks = health.ETanks;
            currentETanks = health.CurrentETanks;
            this.health = health.MyHealth;
            eReserves = health.EReserves;
            eMaxReserves = health.EMaxReserves;
            maxHealth = health.maxHealth;

            mReserves = gun.limitedAmmo[0].actualReserve;
            mMaxReserves = gun.limitedAmmo[0].maxReserve;
            sReserves = gun.limitedAmmo[1].actualReserve;
            sMaxReserves = gun.limitedAmmo[1].maxReserve;

            interactableObjects = new(RuntimeData.instance.InteractableObjects);
            enemiesList = new(RuntimeData.instance.Gadoras);
            bossesList = new(RuntimeData.instance.DefeatedBosess);
            doorsUnlocked = new(RuntimeData.instance.OpenedDoors);

            position[0] = RuntimeData.instance.Position.x;
            position[1] = RuntimeData.instance.Position.y;

            mapTerminals = new(RuntimeData.instance.MapStations);

            tasks = RuntimeData.instance.Tasks;
        }

    }
}