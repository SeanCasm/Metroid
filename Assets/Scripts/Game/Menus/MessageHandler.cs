using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using MetroidDX.Events;

namespace MetroidDX.Game.UI
{
    public class MessageHandler : MonoBehaviour
    {
        public static MessageHandler instance;
        private TextMeshProUGUI messageText;
        private void OnEnable()
        {
            PlayerEvents.current.onPlayerDeathStart += HideMessage;

        }
        private void OnDisable()
        {
            PlayerEvents.current.onPlayerDeathStart -= HideMessage;

        }
        private void Start()
        {
            instance = this;
            messageText = GetComponent<TextMeshProUGUI>();
        }

        public void SetMessage(string msg, float hideIn)
        {
            messageText.text = msg;
            StartCoroutine("HideMessage", hideIn);
        }
        IEnumerator HideMessage(float hideIn)
        {
            yield return new WaitForSecondsRealtime(hideIn);
            messageText.text = "";
        }
        public void HideMessage()
        {
            messageText.text = "";
        }

    }
}
