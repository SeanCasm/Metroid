using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using TMPro;
using UnityEngine.Events;
using MetroidDX.Data;
using MetroidDX.GameInput;

namespace MetroidDX.Game.UI
{
    public class Slots : MonoBehaviour
    {
        [SerializeField] GameObject[] energySlots, missileSlots, superMissileSlots, superBombSlots, stickySlots;
        [SerializeField] RectTransform[] energyTanksStack1, energyTanksStack2;
        [SerializeField] RectTransform[] healthShadowsStack1, healthShadowsStack2;
        [SerializeField] SaveAndLoad saveLoad;
        [Tooltip("Array of play time in order: slot-1,slot-2,slot-3")]
        [SerializeField] TextMeshProUGUI[] times;
        private GameData data;
        public int slotIndex { get; set; }
        // Start is called before the first frame update
        void Start()
        {
            string rebinds = PlayerPrefs.GetString("rebinds", string.Empty);
            // if (!string.IsNullOrEmpty(rebinds)) inputManager.LoadFromJson(rebinds);
            LoadDataToSlots();
        }
        public bool SlotHasData(int slotIndex)
        {
            return SaveSystem.FileExists(slotIndex);
        }
        public void LoadDataToSlots()
        {
            for (int i = 0; i < 3; i++)
            {
                if (SaveSystem.FileExists(i))
                {
                    data = SaveSystem.LoadPlayerSlot(i);
                    ShowItems(i);
                }
            }
        }
        void ShowItems(int slotIndex)
        {
            int totalTanks = data.totalETanks;
            for (int i = 0; i < 4; i++)
            {
                if (!data.ammoMunition.ContainsKey(i))
                    continue;

            }
            if (data.ammoMunition.ContainsKey(0))
            {
                missileSlots[slotIndex].SetActive(true);
                missileSlots[slotIndex].GetComponentInChildren<TextMeshProUGUI>().text = data.ammoMunition[0].Item1.ToString();
            }
            if (data.ammoMunition.ContainsKey(1))
            {
                superMissileSlots[slotIndex].SetActive(true);
                superMissileSlots[slotIndex].GetComponentInChildren<TextMeshProUGUI>().text = data.ammoMunition[1].Item1.ToString();
            }
            if (data.ammoMunition.ContainsKey(2))
            {
                superBombSlots[slotIndex].SetActive(true);
                superBombSlots[slotIndex].GetComponentInChildren<TextMeshProUGUI>().text = data.ammoMunition[2].Item1.ToString();
            }
            if (data.ammoMunition.ContainsKey(3))
            {
                stickySlots[slotIndex].SetActive(true);
                stickySlots[slotIndex].GetComponentInChildren<TextMeshProUGUI>().text = data.ammoMunition[3].Item1.ToString();
            }

            times[slotIndex].text = data.timeString;
            energySlots[slotIndex].SetActive(true);
            energySlots[slotIndex].GetComponent<TextMeshProUGUI>().text = $"Energy: {data.health.ToString()}";

            energyTanksStack1[slotIndex].sizeDelta = new Vector2(Mathf.Clamp(data.currentETanks * 16, 0, 96), 16);
            healthShadowsStack1[slotIndex].sizeDelta = new Vector2(Mathf.Clamp(totalTanks * 16, 0, 96), 16);
            if (totalTanks * 16 > 96)
            {
                healthShadowsStack2[slotIndex].sizeDelta = new Vector2(Mathf.Clamp(data.currentETanks * 16, 0, 96), 16);
                energyTanksStack2[slotIndex].sizeDelta = new Vector2(Mathf.Clamp((totalTanks - 6) * 16, 0, 96), 16);
            }
        }
        //Called in the delete save panel
        public void DeleteGameSlotData(int slotToDelete)
        {
            SaveSystem.ErasePlayerSlot(slotToDelete);
            times[slotToDelete].text = "00:00:00.00";
            missileSlots[slotToDelete].SetActive(false);
            superMissileSlots[slotToDelete].SetActive(false);
            superBombSlots[slotToDelete].SetActive(false);
            stickySlots[slotToDelete].SetActive(false);
            energyTanksStack1[slotToDelete].sizeDelta = new Vector2(0, 0);
            energyTanksStack2[slotToDelete].sizeDelta = new Vector2(0, 0);
            energySlots[slotToDelete].SetActive(false);
        }

        public void Play()
        {
            DataHandler.currentSlot = slotIndex;
            if (SaveSystem.FileExists(slotIndex))
            {
                //load game data
                SaveAndLoad.newGame = false;
                saveLoad.LoadPlayerSlot(slotIndex);
                DataHandler.gameData = data;
                SceneHandler.current.LoadFromSaveGame();

            }
            else
            {
                //new game
                SaveAndLoad.newGame = true;
                if (!DataHandler.isRestarting) SceneHandler.current.LoadFromNewGame();
                else SceneHandler.current.LoadFromRetryScreen();
            }
        }
    }
}