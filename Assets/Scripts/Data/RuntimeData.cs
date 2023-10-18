using System.Collections.Generic;
using MetroidDX.Game.Map;
using MetroidDX.Game.Scenes;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace MetroidDX.Data
{
    public class RuntimeData : MonoBehaviour
    {
        public static RuntimeData instance;
        public BaseData SelectedData { get; set; }
        public static bool newGame, recentlyLoadedGame;
        public int CurrentSlot { get; set; }
        public PersistentData GameData { get; set; }
        public GameObject CurrentScenario { get; set; }
        public CurrentZone Scenario { get; set; }
        public Vector2 Position { get; set; }
        public List<int> Tasks { get; private set; } = new();
        public Dictionary<int, bool> InteractableObjects { get; private set; } = new();
        public List<int> DefeatedBosess { get; private set; } = new();
        public List<int> MapStations { get; private set; } = new();
        public List<int> OpenedDoors { get; private set; } = new();
        public List<int> Gadoras { get; private set; } = new();
        public bool IsFinalMissionCompleted { get; set; }
        public int TotalItemsCollected { get; set; } = 0;
        public string GameTime { get; set; } = "23:59.99";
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
        public bool HasBoss(int id) => DefeatedBosess.Exists(item => item == id);
        public void AddEnemy(int id) => Gadoras.Add(id);
        public void AddBoss(int id) => DefeatedBosess.Add(id);
        public void AddDoor(int id) => OpenedDoors.Add(id);
        public bool MapTerminalIsUsed(int id) => MapStations.Contains(id);
        public bool HasEnemy(int id) => Gadoras.Contains(id);
        public bool DoorExist(int id) => OpenedDoors.Contains(id);
        public bool CheckBossExistence(int id) => DefeatedBosess.Contains(id);
        public void InitDoorsList(List<int> newList) => OpenedDoors = newList;
        public void InitGadoraList(List<int> newList) => Gadoras = newList;
        public void InitBossList(List<int> newList) => DefeatedBosess = newList;
        public void InitMapTerminalsList(List<int> newList) => MapStations = newList;
        public void AddMapTerminal(int id) => MapStations.Add(id);
        public Vector2 FloatArrayToVector2() => new(GameData.position[0], GameData.position[1]);
        private void Awake()
        {
            instance = this;
        }
        private void LoadToPlayer()
        {
            GameEssentials.current.handCannon.LoadData(GameData);
            GameEssentials.current.playerHealth.LoadHealth(GameData);
            GameEssentials.current.playerInventory.LoadInventory(GameData);
            GameEssentials.current.playerController.transform.position = new Vector3(GameData.position[0], GameData.position[1], 0);
        }
        private void LoadToMap()
        {
            GameMapData gameMapData = FindObjectOfType<GameMapData>();
            gameMapData.LoadMap(GameData);
        }
        private void LoadToGameSession()
        {
            InitBossList(GameData.bossesList);
            InitGadoraList(GameData.enemiesList);
            InitMapTerminalsList(GameData.mapTerminals);
            InitDoorsList(GameData.doorsUnlocked);
            InteractableObjects = GameData.interactableObjects;
            Tasks = GameData.tasks;
        }
        public void UnloadScenario()
        {
            Destroy(CurrentScenario);
        }
        public CurrentZone LoadScenarioToRuntimeData(AsyncOperationHandle<GameObject> obj)
        {
            CurrentScenario = obj.Result;
            ScenarioInfo scn = CurrentScenario.GetComponent<ScenarioInfo>();
            string prefabPath = scn.PrefabPath;
            Scenario = new CurrentZone(prefabPath, scn.scenarioName);
            return Scenario;
        }
        public void LoadData()
        {
            if (newGame)
            {
                recentlyLoadedGame = false;

                GameEssentials.current.handCannon.LoadDefaultData(SelectedData);
                GameEssentials.current.playerInventory.LoadDefaultData(SelectedData);
                GameEssentials.current.playerHealth.LoadDefaultData(SelectedData);
            }
            else
            {
                recentlyLoadedGame = true;

                LoadToPlayer();
                LoadToMap();
                LoadToGameSession();
                TimeCounter.instance.time = GameData.time;
            }
        }
        public Vector2 GetSpawnPosition() => newGame ? GameScene.spawn : FloatArrayToVector2();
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