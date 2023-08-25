using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Events;
using MetroidDX.Data;

namespace MetroidDX.Game.UI
{
    public class Slots : MonoBehaviour
    {
        [SerializeField] GameObject[] energySlots, missileSlots, superMissileSlots, superBombSlots, stickySlots;
        [SerializeField] RectTransform[] energyTanksStack1, energyTanksStack2;
        [SerializeField] RectTransform[] healthShadowsStack1, healthShadowsStack2;
        [SerializeField] UnityEvent<int> onChooseDifficult;
        [SerializeField] MetroidDX.Game.Scenes.MainScene mainScene;
        [Tooltip("Array of play time in order: slot-1,slot-2,slot-3")]
        [SerializeField] TextMeshProUGUI[] times;
        private PersistentData[] data;
        public int slotIndex { get; set; }
        void Start()
        {
            LoadDataToSlots();
        }
        public bool SlotHasData(int slotIndex) => SaveSystem.FileExists(slotIndex);
        public void LoadDataToSlots()
        {
            data = new PersistentData[3];
            for (int i = 0; i < 3; i++)
            {
                if (SaveSystem.FileExists(i))
                {
                    data[i] = SaveSystem.LoadPlayerSlot(i);
                    ShowItems(i);
                }
            }
        }
        void ShowItems(int slotIndex)
        {
            PersistentData data = this.data[slotIndex];
            int totalTanks = data.totalETanks;
            for (int i = 0; i < 4; i++)
            {
                if (!data.ammunition.ContainsKey(i))
                    continue;

            }
            if (data.ammunition.ContainsKey(0))
            {
                missileSlots[slotIndex].SetActive(true);
                missileSlots[slotIndex].GetComponentInChildren<TextMeshProUGUI>().text = data.ammunition[0].Item1.ToString();
            }
            if (data.ammunition.ContainsKey(1))
            {
                superMissileSlots[slotIndex].SetActive(true);
                superMissileSlots[slotIndex].GetComponentInChildren<TextMeshProUGUI>().text = data.ammunition[1].Item1.ToString();
            }
            if (data.ammunition.ContainsKey(2))
            {
                superBombSlots[slotIndex].SetActive(true);
                superBombSlots[slotIndex].GetComponentInChildren<TextMeshProUGUI>().text = data.ammunition[2].Item1.ToString();
            }
            if (data.ammunition.ContainsKey(3))
            {
                stickySlots[slotIndex].SetActive(true);
                stickySlots[slotIndex].GetComponentInChildren<TextMeshProUGUI>().text = data.ammunition[3].Item1.ToString();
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
            energyTanksStack1[slotToDelete].sizeDelta = Vector2.zero;
            energyTanksStack2[slotToDelete].sizeDelta = Vector2.zero;
            healthShadowsStack1[slotToDelete].sizeDelta = Vector2.zero;
            healthShadowsStack2[slotToDelete].sizeDelta = Vector2.zero;
            energySlots[slotToDelete].SetActive(false);
        }

        public void Play()
        {
            RuntimeData.instance.NavigationMenu = NavigationMenu.None;

            if (SaveSystem.FileExists(slotIndex))
            {
                //load game data
                RuntimeData.newGame = false;
                RuntimeData.instance.GameData = data[slotIndex];
                RuntimeData.instance.CurrentSlot = slotIndex;
                mainScene.LoadFromSaveGame();
            }
            else
            {
                onChooseDifficult?.Invoke(slotIndex);
                RuntimeData.newGame = true;
            }
        }
    }
}