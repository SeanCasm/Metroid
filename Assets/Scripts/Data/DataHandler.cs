using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.Map;
using UnityEngine;
namespace MetroidDX.Data
{
    public static class DataHandler
    {
        public static string sectorName;
        public static int currentSlot;
        public static GameData gameData;
        public static float[] position = new float[3];
        public static NavigationMenu navigationMenu = NavigationMenu.None;
        private static void LoadToPlayer()
        {
            References.current.handCannon.LoadData(gameData);
            References.current.playerHealth.LoadHealth(gameData);
            References.current.playerInventory.LoadInventory(gameData);
            References.current.playerController.transform.position = new Vector3(gameData.position[0], gameData.position[1], 0);
        }
        private static void LoadToMap()
        {
            GameMapData gameMapData = GameObject.FindObjectOfType<GameMapData>();
            gameMapData.LoadMap(gameData);
        }
        private static void LoadToGameSession()
        {
            GameSessionData.instance.InitBossList(gameData.allBosses);
            GameSessionData.instance.InitGadoraList(gameData.allGadora);
            GameSessionData.instance.InitMapTerminalsList(gameData.mapTerminals);
            GameSessionData.instance.InitDoorsList(gameData.doorsUnlocked);
        }
        public static void LoadPlayerDefaultData()
        {
            References.current.handCannon.LoadDefaultData();
            References.current.playerHealth.LoadDefaultData();
            References.current.playerInventory.LoadDefaultData();
        }
        public static void LoadAll()
        {
            LoadToPlayer();
            LoadToMap();
            LoadToGameSession();
            TimeCounter.instance.time = gameData.time;
        }
    }
    public enum NavigationMenu
    {
        None, Main, Pause, Options, Audio, Video, KeyBinding, SlotsPanel, InSlot
    }
}
