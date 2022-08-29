using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using MetroidDX.Events;
using UnityEngine.UI;

namespace MetroidDX.Game.UI
{
    public class GameUI : MonoBehaviour
    {
        #region Properties
        [SerializeField] TextMeshProUGUI health;
        [SerializeField] Image healthStack1, healthStack2;
        [SerializeField] Image healthShadowStack1, healthShadowStack2;
        [SerializeField] List<GameObject> hudElements;
        private Dictionary<int, GameObject> ammoElements = new Dictionary<int, GameObject>();
        private void Start()
        {
            for (int i = 0; i < hudElements.Count; i++)
            {
                ammoElements.Add(i, hudElements[i]);
            }
        }
        private void OnEnable()
        {
            GameEvents.instance.onUpdateAmmo += UpdateText;
            GameEvents.instance.onUpdateAmmoSelection += UpdateSelection;
            GameEvents.instance.onAmmoItemAcquired += SetEnable;
            GameEvents.instance.onUpdateHealth += UpdateHealth;
        }
        private void OnDisable()
        {
            GameEvents.instance.onUpdateAmmo -= UpdateText;
            GameEvents.instance.onUpdateAmmoSelection -= UpdateSelection;
            GameEvents.instance.onAmmoItemAcquired -= SetEnable;
            GameEvents.instance.onUpdateHealth -= UpdateHealth;
        }
        #endregion
        private void UpdateText(int id, int amount)
        {
            ammoElements[id].GetChild(0).GetComponent<TextMeshProUGUI>().text = amount.ToString();
        }
        private void UpdateSelection(int id, bool select)
        {
            ammoElements[id].GetChild(1).SetActive(select);
        }
        public void SetEnable(int id)
        {
            ammoElements[id].SetActive(true);
        }
        public void UpdateHealth(int amount, int tanks, int healthRound)
        {
            health.text = "Energy: " + amount.ToString();
            healthStack1.rectTransform.sizeDelta = new Vector2(Mathf.Clamp(tanks * 16, 0, 96), 16);
            healthShadowStack1.rectTransform.sizeDelta = new Vector2(Mathf.Clamp((healthRound - 1) * 16, 0, 96), 16);
            if (tanks * 16 > 96)
            {
                healthStack2.rectTransform.sizeDelta = new Vector2(Mathf.Clamp((tanks - 6) * 16, 0, 96), 16);
                healthShadowStack2.rectTransform.sizeDelta = new Vector2(Mathf.Clamp(((healthRound - 1) - 6) * 16, 0, 96), 16);
            }
        }
       
    }
}