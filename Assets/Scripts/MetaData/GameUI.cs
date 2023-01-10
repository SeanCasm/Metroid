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
        public static GameUI current;
        #region Properties
        [SerializeField] TextMeshProUGUI health, healthAdd;
        [SerializeField] Image healthStack1, healthStack2;
        [SerializeField] Image healthShadowStack1, healthShadowStack2;
        [SerializeField] Image dashProgress, dashIcon;
        [SerializeField] List<GameObject> hudElements;
        private Dictionary<int, GameObject> ammoElements = new Dictionary<int, GameObject>();
        private Dictionary<int, (TextMeshProUGUI curr, TextMeshProUGUI max)> ammoText =
        new Dictionary<int, (TextMeshProUGUI, TextMeshProUGUI)>();
        private void Start()
        {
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
            GameEvents.instance.onUpdateAmmo += UpdateText;
            GameEvents.instance.onUpdateAmmoSelection += UpdateSelection;
            GameEvents.instance.onAmmoItemAcquired += SetEnable;
            GameEvents.instance.onUpdateHealth += UpdateHealth;
            GameEvents.instance.onDashPickedUp += EnableDash;

            PlayerEvents.current.onDashStart += UpdateDashBar;
        }
        private void OnDisable()
        {
            GameEvents.instance.onUpdateAmmo -= UpdateText;
            GameEvents.instance.onUpdateAmmoSelection -= UpdateSelection;
            GameEvents.instance.onAmmoItemAcquired -= SetEnable;
            GameEvents.instance.onUpdateHealth -= UpdateHealth;
            GameEvents.instance.onDashPickedUp -= EnableDash;

            PlayerEvents.current.onDashStart -= UpdateDashBar;
        }
        #endregion
        private void EnableDash()
        {
            dashIcon.gameObject.SetActive(true);
        }
        private void UpdateDashBar()
        {
            dashProgress.rectTransform.sizeDelta = new Vector2(0, 2);
            dashIcon.color = new Color(.4f, .4f, .4f);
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
            RectTransform rt = dashProgress.rectTransform;
            while (rt.sizeDelta.x < 30)
            {
                rt.sizeDelta = new Vector2(rt.sizeDelta.x + (30 / 2 * Time.deltaTime), 2);
                yield return null;
            }
            rt.sizeDelta = new Vector2(30, 2);
            dashIcon.color = new Color(1, 1, 1);
            PlayerEvents.current.DashCompletedLoad();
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