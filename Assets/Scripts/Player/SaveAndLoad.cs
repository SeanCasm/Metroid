using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game;
using MetroidDX.Game.Map;
using UnityEngine;
namespace MetroidDX.Data
{
    public class SaveAndLoad : MonoBehaviour
    {
        private GameData data;
        public static bool newGame;
        
        public void LoadPlayerSlot(int slotIndex)
        {
            data = SaveSystem.LoadPlayerSlot(slotIndex);
            if (data == null)
            {
                return;
            }
            else
            {
                DataHandler.currentSlot = slotIndex;
                dataLoader();
            }
        }
        /// <summary>
        /// Load all the game data
        /// </summary>
        /// <param name="data">reference to GameData script to load the game data</param>
        private void dataLoader()
        {
            DataHandler.sectorName = data.actualSector;
            Vector3 position = new Vector3();
            position.x = data.position[0];
            position.y = data.position[1];
            position.z = 0;
            SceneHandler.current.LoadFromSaveGame();
        }
    }
}
