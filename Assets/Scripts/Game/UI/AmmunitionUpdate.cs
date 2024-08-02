using MetroidDX.Events;
using TMPro;
using UnityEngine;

namespace MetroidDX.Game.UI
{
    /// <summary>
    /// Attached in each ammunition HUD element
    /// </summary>
    public class AmmunitionUpdate : MonoBehaviour
    {
        [SerializeField] string ammunitionName;
        [SerializeField] GameObject ammunitionHUD;
        [SerializeField] GameObject selectedImage;
        [SerializeField] TextMeshProUGUI currentAmmunition;
        [SerializeField] TextMeshProUGUI maxAmmunition;
        private void OnEnable()
        {
            GameEvents.instance.OnUpdateAmmo += UpdateText;
            GameEvents.instance.OnUpdateAmmoSelection += UpdateSelection;
        }
        private void OnDisable()
        {
            GameEvents.instance.OnUpdateAmmo -= UpdateText;
            GameEvents.instance.OnUpdateAmmoSelection -= UpdateSelection;
        }
        private void UpdateSelection(string ammunitionName, bool select)
        {
            if (this.ammunitionName == ammunitionName)
                selectedImage.SetActive(select);
        }
        public void EnableAmmunitionItem()
        {
            ammunitionHUD.SetActive(true);
        }
        private void UpdateText(string ammunitionName, int amount, int maxAmmo)
        {
            if (this.ammunitionName == ammunitionName)
            {
                EnableAmmunitionItem();
                currentAmmunition.text = amount.ToString();
                maxAmmunition.text = maxAmmo.ToString();
            }
        }
    }
}