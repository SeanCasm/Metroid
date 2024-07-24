using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace MetroidDX.Game.UI
{
    public class Supply : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI supplyText;
        [SerializeField] AudioSource audioSource;
        /// <summary>
        /// Called from UnityEvent from PlayerHealth
        /// </summary>
        /// <param name="amount"></param>
        /// <param name="max"></param>
        public void UpdateText(int amount, int max)
        {
            if (audioSource != null && !audioSource.isPlaying)
                audioSource.Play();
            supplyText.text = $"{amount}/{max}";
        }
    }

}
