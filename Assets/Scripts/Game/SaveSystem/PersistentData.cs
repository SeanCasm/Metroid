using System.Collections.Generic;
using MetroidDX.Game.Map;
using MetroidDX.Player;

namespace MetroidDX.Data
{
    [System.Serializable]
    public class PersistentData
    {
        public readonly float[] position = new float[2];
        public readonly string actualRoom, selectedBeam = "small_beam";
        public readonly List<int> reserves = new();
        public readonly List<TaskStatus> tasks = new();
        public readonly Dictionary<string, Ammunition> ammunition = new();
        public readonly Dictionary<string, ItemStatusOnInventory> items = new();
        public readonly Dictionary<int, bool> interactableObjects = new();
        public readonly List<int> destroyables = new();
        public readonly HealthStats healthStats = null;
        public readonly EnergyReserves energyReserves = null;
        public readonly Dictionary<int, TileMapData> tilesData = new();
        public readonly float time;
        public readonly bool IsFinalMission;
        public readonly int initialAmmunitionsSelected = 0;
        public PersistentData(PlayerInventory inventory, PlayerHealth health, GameMapData map, HandCannon gun)
        {
            IsFinalMission = RuntimeData.instance.IsFinalMissionCompleted;

            actualRoom = RuntimeData.instance.Scenario.prefabPath;

            selectedBeam = gun.SelectedBeamName;
            ammunition = gun.LimitedAmmo;
            tilesData = map.BoundariesTiles;
            initialAmmunitionsSelected = gun.InitialAmmunitionsSelected;

            time = TimeCounter.time;

            reserves = new(inventory.Reserves);
            items = inventory.GetItemStatuses();
            healthStats = health.stats;
            energyReserves = health.energyReserves;

            interactableObjects = new(RuntimeData.instance.InteractableObjects);
            destroyables = new(RuntimeData.instance.Destroyables);

            position[0] = RuntimeData.instance.Position.x;
            position[1] = RuntimeData.instance.Position.y;

            tasks = RuntimeData.instance.CompletedTasks;
        }

    }
}