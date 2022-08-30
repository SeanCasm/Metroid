using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.Map;
using MetroidDX.Player.Gun;
using MetroidDX.Player.Health;
using MetroidDX.Player.Inventory;
using UnityEngine;
namespace MetroidDX.Data
{
    public static class DataHandler
    {
        public static string sectorName;
        public static int currentSlot;
        public static GameData gameData;
        public static bool isRestarting;
        public static float[] position = new float[3];

        private static void LoadToPlayer()
        {
            PlayerScriptsRefs.current.handCannon.LoadData(gameData);
            PlayerScriptsRefs.current.playerHealth.LoadHealth(gameData);
            PlayerScriptsRefs.current.playerInventory.LoadInventory(gameData);
        }
        private static void LoadToMap()
        {
            GameMapData gameMapData = GameObject.FindObjectOfType<GameMapData>();
            gameMapData.LoadMap(gameData);
        }
        private static void LoadToGameSession()
        {
            GameSessionData.instance.InitBossList(gameData.bossesDefeated);
            GameSessionData.instance.InitMapTerminalsList(gameData.mappers);
            GameSessionData.instance.InitDoorsList(gameData.doorsUnlocked);
        }
        public static void LoadPlayerDefaultData()
        {
            PlayerScriptsRefs.current.playerHealth.LoadDefaultData();
            PlayerScriptsRefs.current.playerInventory.LoadDefaultData();
            PlayerScriptsRefs.current.handCannon.LoadDefaultData();
        }
        public static void LoadAll()
        {
            LoadToPlayer();
            LoadToMap();
            LoadToGameSession();
            TimeCounter.instance.time = gameData.time;
        }
    }
}
