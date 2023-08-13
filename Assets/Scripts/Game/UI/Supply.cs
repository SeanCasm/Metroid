using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace MetroidDX.Game.UI
{
    /// <summary>
    /// Attached in menu items buttons for supply panel UI
    /// </summary>
    public class Supply : MonoBehaviour
    {
        private TextMeshProUGUI supplyText;
        private AudioSource audioSource;
        private void Start()
        {
            audioSource = GetComponent<AudioSource>();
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

            if (audioSource != null && !audioSource.isPlaying)
                audioSource.Play();
            supplyText.text = $"{amount}/{max}";
        }
    }

}
