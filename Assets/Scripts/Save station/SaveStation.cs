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
        public static bool loaded;
        private void OnDisable()
        {
            loaded = false;
        }
        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player") && !loaded && !PlayerScriptsRefs.current.pStatus.isMorphball)
            {
                loaded = true;
                PlayerScriptsRefs.current.OnSaveStation(spawn.position);
                SaveGame();
            }
        }
        private void OnSaveStation()
        {
            PauseInput.instance.Disable();
            GameMenuInput.instance.Disable();
            HandCannonInput.instance.Disable();
        }
        private void SaveGame()
        {
            DataHandler.position = new float[] { spawn.position.x, spawn.position.y, spawn.position.z };
            DataHandler.sectorName = sectorName;
            SaveSystem.SavePlayerSlot(
                PlayerScriptsRefs.current.playerInventory,
                PlayerScriptsRefs.current.playerHealth,
                References.instance.gameMapData,
                DataHandler.position,
                sectorName,
                DataHandler.currentSlot,
                PlayerScriptsRefs.current.handCannon
            );
            Invoke("StopSave", 3f);
        }
        #region Private methods
        void StopSave()
        {
            PlayerScriptsRefs.current.playerController.SetConstraints(RigidbodyConstraints2D.FreezeRotation);
            PlayerScriptsRefs.current.playerController.SetAnimation(14, false);
            PauseInput.instance.Enable();
            GameMenuInput.instance.Enable();
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
        }
        #endregion
    }
}