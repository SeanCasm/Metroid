using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using MetroidDX.Game.UI;
using MetroidDX.GameInput;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Interactable
{

    public class SaveStation : MonoBehaviour
    {
        [SerializeField] Transform spawn;
        public static bool loaded;
        private string sectorName;
        private void Start()
        {
            sectorName = transform.parent.name;
            if (sectorName.EndsWith("(Clone)"))
                sectorName = sectorName.Split("(")[0];
        }
        private void OnDisable()
        {
            loaded = false;
        }
        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player") && !loaded
            && References.current.playerController.groundState != GroundState.Morphball)
            {
                loaded = true;
                References.current.playerController.OnSave(spawn.position, 2f);
                OnSaveStation();
            }
        }
        private void OnSaveStation()
        {
            Pause.current.Disable();
            HandCannonInput.instance.Disable();
            MessageHandler.instance.SetMessage("Save completed");
            DataHandler.position = new float[] { spawn.position.x, spawn.position.y, spawn.position.z };
            DataHandler.sectorName = sectorName;
            SaveSystem.SavePlayerSlot(
                References.current.playerInventory,
                References.current.playerHealth,
                References.current.gameMapData,
                References.current.handCannon
            );
        }
        #region Private methods

        #endregion
    }
}