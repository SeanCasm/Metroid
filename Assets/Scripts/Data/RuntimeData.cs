using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.Map;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace MetroidDX.Data
{
    public class RuntimeData : MonoBehaviour
    {
        public static RuntimeData instance;
        public BaseData choosedData { get; set; }
        public static bool newGame;
        public int currentSlot { get; set; }
        public PersistentData gameData { get; set; }
        public CurrentZone scenario { get; set; }
        public float[] position { get; set; } = new float[3];
        public List<int> tasks = new();
        public NavigationMenu navigationMenu { get; set; } = NavigationMenu.None;
        public List<int> bosess { get; private set; } = new();
        public List<int> mapTerminals { get; private set; } = new();
        public List<int> doors { get; private set; } = new();
        public List<int> gadora { get; private set; } = new();
        public bool HasBoss(int id) => bosess.Exists(item => item == id);
        public void AddGadora(int id) => gadora.Add(id);
        public void AddBoss(int id) => bosess.Add(id);
        public void AddDoor(int id) => doors.Add(id);
        public bool MapTerminalIsUsed(int id) => mapTerminals.Contains(id);
        public bool GadoraExist(int id) => gadora.Contains(id);
        public bool DoorExist(int id) => doors.Contains(id);
        public bool CheckBossExistence(int id) => bosess.Contains(id);
        public void InitDoorsList(List<int> newList) => doors = newList;
        public void InitGadoraList(List<int> newList) => gadora = newList;
        public void InitBossList(List<int> newList) => bosess = newList;
        public void InitMapTerminalsList(List<int> newList) => mapTerminals = newList;
        public void AddMapTerminal(int id) => mapTerminals.Add(id);
        private void Awake()
        {
            instance = this;
        }
        private void LoadToPlayer()
        {
            GameEssentials.current.handCannon.LoadData(gameData);
            GameEssentials.current.playerHealth.LoadHealth(gameData);
            GameEssentials.current.playerInventory.LoadInventory(gameData);
            GameEssentials.current.playerController.transform.position = new Vector3(gameData.position[0], gameData.position[1], 0);
        }
        private void LoadToMap()
        {
            GameMapData gameMapData = GameObject.FindObjectOfType<GameMapData>();
            gameMapData.LoadMap(gameData);
        }
        private void LoadToGameSession()
        {
            InitBossList(gameData.bossesList);
            InitGadoraList(gameData.gadorasList);
            InitMapTerminalsList(gameData.mapTerminals);
            InitDoorsList(gameData.doorsUnlocked);
        }
        public void LoadInitialKit()
        {
            GameEssentials.current.handCannon.LoadDefaultData(choosedData);
            GameEssentials.current.playerInventory.LoadDefaultData(choosedData);
            GameEssentials.current.playerHealth.LoadDefaultData(choosedData);
        }
        public void LoadAll()
        {
            LoadToPlayer();
            LoadToMap();
            LoadToGameSession();
            TimeCounter.instance.time = gameData.time;
        }
    }
    public enum NavigationMenu
    {
        None, Main, Pause, Options, Audio, Video, KeyBinding, SlotsPanel, InSlot, ChooseDifficult
    }
    public struct CurrentZone
    {
        public string zoneName, prefabName;
        public GameObject scenarioRef;
        public CurrentZone(GameObject scenarioRef, string prefabName)
        {
            this.zoneName = scenarioRef.GetComponent<ZoneName>().zoneName;
            this.prefabName = prefabName;
            this.scenarioRef = scenarioRef;
        }
    }
}
