using System.Collections.Generic;
using MetroidDX.Events;
using MetroidDX.Player;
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
        public List<TaskStatus> CompletedTasks { get; private set; } = new();
        public Dictionary<int, bool> InteractableObjects { get; private set; } = new();
        public List<int> Destroyables { get; private set; } = new();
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
        public void AddTask(TaskStatus task) => CompletedTasks.Add(task);
        public void AddElementDestroyed(int id) => Destroyables.Add(id);
        public bool HasElementDestroyed(int id) => Destroyables.Contains(id);
        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(this);
            }
            else
            {
                Destroy(instance.gameObject);
                instance = this;
                DontDestroyOnLoad(this);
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
            // A new game that was never saved has no slot file to reload: retry it as a new game
            if (newGame && !SaveSystem.FileExists(CurrentSlot))
            {
                ResetSession();
                return;
            }
            LoadData(CurrentSlot);
        }
        private void ResetSession()
        {
            Destroyables = new();
            InteractableObjects = new();
            CompletedTasks = new();
            IsFinalMissionCompleted = false;
            Position = Spawnpoint;
        }
        private void LoadToGameSession(PersistentData gameData)
        {
            Destroyables = gameData.destroyables;
            InteractableObjects = gameData.interactableObjects;
            CompletedTasks = gameData.tasks;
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