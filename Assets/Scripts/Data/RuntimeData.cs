using System.Collections.Generic;
using MetroidDX.Events;
using MetroidDX.Game.Map;
using MetroidDX.Scriptables;
using UnityEngine;

namespace MetroidDX.Data
{
    public class RuntimeData : MonoBehaviour
    {
        public static RuntimeData instance;
        public BaseData SelectedData { get; set; }
        public static bool newGame, recentlyLoadedGame;
        public int CurrentSlot { get; private set; }
        public CurrentZone Scenario { get; set; }
        public Vector2 Position { get; set; }
        public List<int> Tasks { get; private set; } = new();
        public Dictionary<int, bool> InteractableObjects { get; private set; } = new();
        public List<int> DefeatedBosess { get; private set; } = new();
        public List<int> MapStations { get; private set; } = new();
        public List<int> OpenedDoors { get; private set; } = new();
        public List<int> Gadoras { get; private set; } = new();
        public bool IsFinalMissionCompleted { get; set; }
        public static Vector2 Spawnpoint { get; private set; } = new(-14.4f, 12.64f);

        #region Final mission properties
        public int TotalItemsCollected { get; set; } = 0;
        public string GameTime { get; set; } = "23:59.99";
        #endregion
        public void UpdateInteractableObject(int id, bool activated)
        {
            if (InteractableObjects.ContainsKey(id))
                InteractableObjects[id] = activated;
            else
                InteractableObjects.Add(id, activated);
        }
        public bool IsInteractableObjectUsed(int id)
        {
            bool exist = InteractableObjects.TryGetValue(id, out bool obj);
            if (exist)
                return obj;

            return false;
        }
        public void AddTask(int taskId) => Tasks.Add(taskId);
        public bool HasBoss(int id) => DefeatedBosess.Contains(id);
        public void AddEnemy(int id) => Gadoras.Add(id);
        public void AddBoss(int id) => DefeatedBosess.Add(id);
        public void AddDoor(int id) => OpenedDoors.Add(id);
        public bool MapTerminalIsUsed(int id) => MapStations.Contains(id);
        public bool HasEnemy(int id) => Gadoras.Contains(id);
        public bool DoorExist(int id) => OpenedDoors.Contains(id);
        public void InitDoorsList(List<int> newList) => OpenedDoors = newList;
        public void InitGadoraList(List<int> newList) => Gadoras = newList;
        public void InitBossList(List<int> newList) => DefeatedBosess = newList;
        public void InitMapTerminalsList(List<int> newList) => MapStations = newList;
        public void AddMapTerminal(int id) => MapStations.Add(id);
        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(this);
            }
            else
            {
                Destroy(this);
            }
        }
        private void OnEnable()
        {
            PlayerEvents.current.OnPlayerDeathStart += Reset;
        }
        private void OnDisable()
        {
            PlayerEvents.current.OnPlayerDeathStart -= Reset;
        }
        void Reset()
        {
            LoadData(CurrentSlot);
        }
        private void LoadToGameSession(PersistentData gameData)
        {
            InitBossList(gameData.bossesList);
            InitGadoraList(gameData.enemiesList);
            InitMapTerminalsList(gameData.mapTerminals);
            InitDoorsList(gameData.doorsUnlocked);
            InteractableObjects = gameData.interactableObjects;
            Tasks = gameData.tasks;
            IsFinalMissionCompleted = gameData.IsFinalMission;
            Position = new Vector2(gameData.position[0], gameData.position[1]);
        }
        public Vector2 GetPosition()
        {
            return newGame ? Spawnpoint : Position;
        }
        public void LoadDataForCurrentSession(IDataLoader[] dataLoaderCollection)
        {
            if (newGame)
            {
                foreach (var d in dataLoaderCollection)
                    d.LoadDefaultData(SelectedData);
            }
            else
            {
                var data = SaveSystem.LoadPlayerSlot(CurrentSlot);
                foreach (var d in dataLoaderCollection)
                    d.LoadFromSaveFileData(data);
            }
        }
        public void NewData(int slot)
        {
            newGame = true;
            CurrentSlot = slot;
            recentlyLoadedGame = false;
        }
        public void LoadData(int slot)
        {
            newGame = false;
            CurrentSlot = slot;
            var gameData = SaveSystem.LoadPlayerSlot(slot);

            LoadToGameSession(gameData);
            recentlyLoadedGame = true;
        }
    }

    public struct CurrentZone
    {
        public string zoneName, prefabPath, mapPath;
        public CurrentZone(string prefabPath, string zoneName)
        {
            this.zoneName = zoneName;
            this.prefabPath = prefabPath;
            this.mapPath = prefabPath.Replace("Scenarios", "Map");
        }

    }
}