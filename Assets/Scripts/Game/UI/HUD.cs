using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using MetroidDX.Events;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Linq;
using MetroidDX.Player;

namespace MetroidDX.Game.UI
{
    public class HUD : MonoBehaviour
    {
        #region Properties
        [SerializeField] TextMeshProUGUI health;
        [SerializeField] Image healthStack1;
        [SerializeField] Image healthShadowStack1;
        [SerializeField] List<Cooldowns> itemCooldowns = new();
        [Serializable]
        public struct Cooldowns
        {
            public string itemName;
            public Image progressBar, itemImage;
        }
        private Dictionary<string, Cooldowns> itemCooldownsMap = new();
        private const float energySizeX = 15;
        private void Start()
        {
            itemCooldownsMap = itemCooldowns.ToDictionary(k => k.itemName, v => v);
        }
        private void OnEnable()
        {
            GameEvents.instance.OnUpdateHealth += UpdateHealth;
        }
        private void OnDisable()
        {
            GameEvents.instance.OnUpdateHealth -= UpdateHealth;
        }
        #endregion
        private void UpdateSize(string itemName, float elapsedTime)
        {
            RectTransform rt = itemCooldownsMap[itemName].progressBar.rectTransform;
            rt.sizeDelta = new Vector2(elapsedTime * 44, rt.sizeDelta.y);
        }
        public void UpdateScrewAttackCooldown(float elapsedTime)
        {
            UpdateSize("screw_attack", elapsedTime);
        }
        public void UpdateSpaceJumpCooldown(float elapsedTime)
        {
            UpdateSize("space_jump", elapsedTime);
        }
        public void UpdateDashCooldown(float elapsedTime)
        {
            UpdateSize("dash", elapsedTime);
        }
        public void UpdateHealth(int amount, HealthStats playerHealthStats)
        {
            health.text = amount.ToString();
            int maxEnergyTanks = Utilities.maxEnergyTanks;
            healthStack1.rectTransform.sizeDelta = new Vector2(Mathf.Clamp(playerHealthStats.CurrentETanks * energySizeX, 0, energySizeX * maxEnergyTanks), 10);
            healthShadowStack1.rectTransform.sizeDelta = new Vector2(Mathf.Clamp((playerHealthStats.HealthRounds - 1) * energySizeX, 0, energySizeX * maxEnergyTanks), 10);
        }

    }
}