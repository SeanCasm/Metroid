using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using MetroidDX.Events;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Linq;

namespace MetroidDX.Game.UI
{
    public class GameUI : MonoBehaviour
    {
        public static GameUI current;
        #region Properties
        [SerializeField] TextMeshProUGUI health;
        [SerializeField] Image healthStack1, healthStack2;
        [SerializeField] Image healthShadowStack1, healthShadowStack2;
        [SerializeField] List<Cooldowns> itemCooldowns = new();
        [Serializable]
        public struct Cooldowns
        {
            public string itemName;
            public Image progressBar, itemImage;
        }
        [SerializeField] List<GameObject> hudElements;
        [SerializeField] UnityEvent onDashCompleted;
        private Dictionary<int, GameObject> ammoElements = new();
        private Dictionary<int, (TextMeshProUGUI curr, TextMeshProUGUI max)> ammoText = new();
        private Dictionary<string, Cooldowns> itemCooldownsMap = new();
        private void Start()
        {
            itemCooldownsMap = itemCooldowns.ToDictionary(k => k.itemName, v => v);
            if (current == null)
                current = this;
            for (int i = 0; i < hudElements.Count; i++)
            {
                ammoElements.Add(i, hudElements[i]);
                (TextMeshProUGUI curr, TextMeshProUGUI max) =
                (
                    hudElements[i].GetChild(0).GetComponent<TextMeshProUGUI>(),
                    hudElements[i].GetChild(2).GetComponent<TextMeshProUGUI>()
                );
                ammoText.Add(i, (curr, max));
            }
        }
        private void OnEnable()
        {
            GameEvents.instance.OnUpdateAmmo += UpdateText;
            GameEvents.instance.OnUpdateAmmoSelection += UpdateSelection;
            GameEvents.instance.OnAmmoItemAcquired += SetEnable;
            GameEvents.instance.OnUpdateHealth += UpdateHealth;
            GameEvents.instance.OnDashPickedUp += EnableDash;

        }
        private void OnDisable()
        {
            GameEvents.instance.OnUpdateAmmo -= UpdateText;
            GameEvents.instance.OnUpdateAmmoSelection -= UpdateSelection;
            GameEvents.instance.OnAmmoItemAcquired -= SetEnable;
            GameEvents.instance.OnUpdateHealth -= UpdateHealth;
            GameEvents.instance.OnDashPickedUp -= EnableDash;

        }
        #endregion
        private void EnableDash()
        {
            itemCooldownsMap["Dash"].itemImage.gameObject.SetActive(true);
        }
        public void StartCooldown()
        {
            itemCooldownsMap["Dash"].progressBar.rectTransform.sizeDelta = new Vector2(0, 2);
            itemCooldownsMap["Dash"].itemImage.color = new Color(.4f, .4f, .4f);
            StartCoroutine(nameof(LoadDash));
        }
        private void UpdateText(int id, int amount, int maxAmmo)
        {
            var (curr, max) = ammoText[id];
            curr.text = amount.ToString();
            max.text = maxAmmo.ToString();
        }
        IEnumerator LoadDash()
        {
            RectTransform rt = itemCooldownsMap["Dash"].progressBar.rectTransform;
            while (rt.sizeDelta.x < 30)
            {
                rt.sizeDelta = new Vector2(rt.sizeDelta.x + (30 / 2 * Time.deltaTime), 2);
                yield return null;
            }
            rt.sizeDelta = new Vector2(30, 2);
            itemCooldownsMap["Dash"].itemImage.color = new Color(1, 1, 1);
            onDashCompleted?.Invoke();
        }
        private void UpdateSelection(int id, bool select)
        {
            ammoElements[id].GetChild(1).SetActive(select);
        }
        public void SetEnable(int id)
        {
            ammoElements[id].SetActive(true);
        }
        public void UpdateScrewAttackCooldown(int count, int max)
        {
            RectTransform rt = itemCooldownsMap["Screw"].progressBar.rectTransform;
            float batches = 30 / max;
            rt.sizeDelta = new Vector2(count * batches, 2);
            itemCooldownsMap["Screw"].itemImage.color = new Color(1, 1, 1);
        }
        public void UpdateSpaceJumpCooldown(int count, int max)
        {
            RectTransform rt = itemCooldownsMap["Space"].progressBar.rectTransform;
            float batches = 30 / max;
            rt.sizeDelta = new Vector2(count * batches, 2);
            itemCooldownsMap["Space"].itemImage.color = new Color(1, 1, 1);
        }
        public void UpdateHealth(int amount, int tanks, int healthRound)
        {
            health.text = amount.ToString();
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