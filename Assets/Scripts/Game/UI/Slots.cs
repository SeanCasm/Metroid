using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Events;
using MetroidDX.Data;
using MetroidDX.Player;

namespace MetroidDX.Game.UI
{
    public class Slots : MonoBehaviour
    {
        [SerializeField] GameObject[] energySlots, missileSlots, superMissileSlots, superBombSlots, stickySlots;
        [SerializeField] RectTransform[] energyTanksStack1;
        [SerializeField] RectTransform[] healthShadowsStack1;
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
        void ShowItems(int index)
        {
            PersistentData data = this.data[index];
            ShowAmmunitionData("missile", index, data, missileSlots);
            ShowAmmunitionData("super_missile", index, data, superMissileSlots);
            ShowAmmunitionData("power_bomb", index, data, superBombSlots);
            ShowAmmunitionData("sticky_bomb", index, data, stickySlots);

            times[index].text = TimeCounter.TimeArrayIntToString(data.time);
            EnableEnergy(data.healthStats, index);
        }
        void ShowAmmunitionData(string ammunitionName, int dataSlotIndex, PersistentData data, GameObject[] slots)
        {
            if (data.ammunition.ContainsKey(ammunitionName))
            {
                Ammunition ammunition = data.ammunition[ammunitionName];
                if (!ammunition.IsLocked)
                    EnableSupply(slots, dataSlotIndex, ammunition.maxAmmo);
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
            healthShadowsStack1[slotToDelete].sizeDelta = Vector2.zero;
            energySlots[slotToDelete].SetActive(false);
        }
        public void PlayFromNewGame()
        {
            MenuHandler.current.NavigationMenu = NavigationMenu.None;
            onChooseDifficult?.Invoke(slotIndex);
            RuntimeData.instance.NewData(slotIndex);
        }
        public void Play()
        {
            MenuHandler.current.NavigationMenu = NavigationMenu.None;

            if (SaveSystem.FileExists(slotIndex))
            {
                //load game data
                RuntimeData.instance.LoadData(slotIndex);
                mainScene.LoadFromSaveGame();
            }
            else
            {
                onChooseDifficult?.Invoke(slotIndex);
                RuntimeData.newGame = true;
            }
        }
        void EnableSupply(GameObject[] supply, int index, int max)
        {
            supply[index].SetActive(true);
            supply[index].GetComponentInChildren<TextMeshProUGUI>().text = $"{max}";
        }

        void EnableEnergy(HealthStats data, int index)
        {
            energySlots[index].SetActive(true);
            energySlots[index].GetComponent<TextMeshProUGUI>().text = $"Energy: {data.CurrentHealth}";

            int sizeXETanks = Utilities.energyTanksUISizeX;
            energyTanksStack1[index].sizeDelta = new(Mathf.Clamp(data.CurrentETanks * sizeXETanks, 0, sizeXETanks * Utilities.maxEnergyTanks), 10);
            healthShadowsStack1[index].sizeDelta = energyTanksStack1[index].sizeDelta;
        }
    }
}