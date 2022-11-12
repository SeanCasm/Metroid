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
        [SerializeField] TextMeshProUGUI health, healthAdd;
        [SerializeField] Image healthStack1, healthStack2;
        [SerializeField] Image healthShadowStack1, healthShadowStack2;
        [SerializeField] List<GameObject> hudElements;
        private Dictionary<int, GameObject> ammoElements = new Dictionary<int, GameObject>();
        private Dictionary<int, (TextMeshProUGUI curr, TextMeshProUGUI max, TextMeshProUGUI add)> ammoText =
        new Dictionary<int, (TextMeshProUGUI, TextMeshProUGUI, TextMeshProUGUI)>();
        private void Start()
        {
            for (int i = 0; i < hudElements.Count; i++)
            {
                ammoElements.Add(i, hudElements[i]);
                (TextMeshProUGUI curr, TextMeshProUGUI max, TextMeshProUGUI add) =
                (
                    hudElements[i].GetChild(0).GetComponent<TextMeshProUGUI>(),
                    hudElements[i].GetChild(2).GetComponent<TextMeshProUGUI>(),
                    hudElements[i].GetChild(3).GetComponent<TextMeshProUGUI>()
                );
                ammoText.Add(i, (curr, max, add));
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
        private void UpdateText(int id, int amount, int maxAmmo, int newAmmo)
        {
            var (curr, max, add) = ammoText[id];
            curr.text = amount.ToString();
            max.text = maxAmmo.ToString();

            if (newAmmo == 0)
                return;

            add.text = "+" + newAmmo.ToString();
            StartCoroutine("FadeText", add);
        }
        IEnumerator FadeText(TextMeshProUGUI add)
        {
            Color color = add.color;
            for (float i = 0; i <= 1; i += Time.deltaTime)
            {
                add.color = new Color(color.r, color.g, color.b, i);
                yield return null;
            }
            yield return new WaitForSeconds(1);
            // fade from opaque to transparent
            // loop over 1 second backwards
            for (float i = 1; i >= 0; i -= Time.deltaTime)
            {
                add.color = new Color(color.r, color.g, color.b, i);
                yield return null;
            }
            add.text = "";
            add.color = color;
        }
        private void UpdateSelection(int id, bool select)
        {
            ammoElements[id].GetChild(1).SetActive(select);
        }
        public void SetEnable(int id)
        {
            ammoElements[id].SetActive(true);
        }
        public void UpdateHealth(int amount, int tanks, int healthRound, int add)
        {
            health.text = "Energy: " + amount.ToString();
            healthStack1.rectTransform.sizeDelta = new Vector2(Mathf.Clamp(tanks * 16, 0, 96), 16);
            healthShadowStack1.rectTransform.sizeDelta = new Vector2(Mathf.Clamp((healthRound - 1) * 16, 0, 96), 16);
            if (tanks * 16 > 96)
            {
                healthStack2.rectTransform.sizeDelta = new Vector2(Mathf.Clamp((tanks - 6) * 16, 0, 96), 16);
                healthShadowStack2.rectTransform.sizeDelta = new Vector2(Mathf.Clamp(((healthRound - 1) - 6) * 16, 0, 96), 16);
            }
            
            if (add == 0)
                return;

            healthAdd.text = "+" + add;
            StartCoroutine("FadeText", healthAdd);
        }

    }
}