using System.Collections.Generic;
using MetroidDX.Game.Map;
using MetroidDX.Player;

namespace MetroidDX.Data
{
    [System.Serializable]
    public class PersistentData
    {
        public float[] position = new float[2];
        public string actualRoom;
        public List<int> reserves = new();
        public List<int> tasks = new();
        public Dictionary<string, Ammunition> ammunition = new();
        public Dictionary<string, ItemStatusOnInventory> items = new();
        public Dictionary<int, bool> interactableObjects = new();
        public List<int> bossesList = new();
        public List<int> enemiesList = new();
        public List<int> mapTerminals = new();
        public HealthStats healthStats = null;
        public EnergyReserves energyReserves = null;
        public Dictionary<int, TileMapData> tilesData = new();
        public List<int> doorsUnlocked = new();
        public string timeString;
        public float time;
        public bool IsFinalMission;
        public PersistentData(PlayerInventory inventory, PlayerHealth health, GameMapData map, HandCannon gun)
        {
            IsFinalMission = RuntimeData.instance.IsFinalMissionCompleted;

            actualRoom = RuntimeData.instance.Scenario.prefabPath;

            ammunition = gun.LimitedAmmo;
            tilesData = map.BoundariesTiles;

            timeString = TimeCounter.instance.TimeArrayIntToString();
            time = TimeCounter.instance.time;

            reserves = new(inventory.Reserves);
            items = inventory.GetItemStatuses();
            healthStats = health.stats;
            energyReserves = health.energyReserves;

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