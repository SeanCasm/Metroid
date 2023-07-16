using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Data
{
    public class SaveAndLoad : MonoBehaviour
    {
        private PersistentData data;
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
                RuntimeData.instance.currentSlot = slotIndex;
                dataLoader();
            }
        }
        /// <summary>
        /// Load all the game data
        /// </summary>
        /// <param name="data">reference to GameData script to load the game data</param>
        private void dataLoader()
        {
            RuntimeData.instance.sectorName = data.actualRoom;
            Vector3 position = new Vector3();
            position.x = data.position[0];
            position.y = data.position[1];
            position.z = 0;
        }
    }
}
