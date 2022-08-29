using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using MetroidDX.GameInput;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Interactable
{

    public class SaveStation : MonoBehaviour
    {
        [SerializeField] Transform spawn;
        [SerializeField] string sectorName;
        private SaveAndLoad saveLoad;
        private int gameSlot;
        public static bool loaded;
        private void OnDisable()
        {
            loaded = false;
        }
        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player") && !loaded
            && References.instance.playerController.GroundState != GroundState.Balled)
            {
                saveLoad = col.GetComponent<SaveAndLoad>();
                loaded = true;
                for (int i = 0; i < 3; i++)
                {
                    if (i == DataHandler.currentSlot) gameSlot = i;
                }
                References.instance.playerController.OnSaveStation(spawn.position);
                SaveGame();
            }
        }
        private void SaveGame()
        {
            DataHandler.position = new float[] { spawn.position.x, spawn.position.y, spawn.position.z };
            DataHandler.sectorName = sectorName;
            SaveSystem.SavePlayerSlot(
                References.instance.playerInventory,
                References.instance.playerHealth,
                References.instance.gameMapData,
                DataHandler.position,
                sectorName,
                DataHandler.currentSlot,
                References.instance.handCannon
            );
            Invoke("StopSave", 3f);
        }
        #region Private methods
        void StopSave()
        {
            References.instance.playerController.SetConstraints(RigidbodyConstraints2D.FreezeRotation);
            References.instance.playerController.SetAnimation(14, false);
            PauseInput.instance.Enable();
            GameMenuInput.instance.Enable();
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
        }
        #endregion
    }
}