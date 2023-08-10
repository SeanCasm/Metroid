using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace MetroidDX.Game.UI
{
    /// <summary>
    /// Attached to menu items buttons for supply panel UI
    /// </summary>
    public class Supply : MonoBehaviour
    {
        private TextMeshProUGUI supplyText;
        private void Start()
        {
            supplyText = GetComponentInChildren<TextMeshProUGUI>();
        }
        /// <summary>
        /// Called from UnityEvent from PlayerHealth
        /// </summary>
        /// <param name="amount"></param>
        /// <param name="max"></param>
        public void UpdateText(int amount, int max)
        {
            if (!supplyText)
                supplyText = GetComponentInChildren<TextMeshProUGUI>();
            supplyText.text = $"{amount}/{max}";
        }
    }

}
