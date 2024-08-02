using System.Collections.Generic;
using MetroidDX.Game.Map;
using MetroidDX.Player;

namespace MetroidDX.Data
{
    [System.Serializable]
    public class PersistentData
    {
        public readonly float[] position = new float[2];
        public readonly string actualRoom;
        public readonly List<int> reserves = new();
        public readonly List<int> tasks = new();
        public readonly Dictionary<string, Ammunition> ammunition = new();
        public readonly Dictionary<string, ItemStatusOnInventory> items = new();
        public readonly Dictionary<int, bool> interactableObjects = new();
        public readonly List<int> bossesList = new();
        public readonly List<int> enemiesList = new();
        public readonly List<int> mapTerminals = new();
        public readonly HealthStats healthStats = null;
        public readonly EnergyReserves energyReserves = null;
        public readonly Dictionary<int, TileMapData> tilesData = new();
        public readonly List<int> doorsUnlocked = new();
        public readonly float time;
        public readonly bool IsFinalMission;
        public PersistentData(PlayerInventory inventory, PlayerHealth health, GameMapData map, HandCannon gun)
        {
            IsFinalMission = RuntimeData.instance.IsFinalMissionCompleted;

            actualRoom = RuntimeData.instance.Scenario.prefabPath;

            ammunition = gun.LimitedAmmo;
            tilesData = map.BoundariesTiles;

            time = TimeCounter.time;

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