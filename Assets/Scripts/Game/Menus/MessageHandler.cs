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
        [Tooltip("Amount of speed for characters to be printed in UI message")]
        [SerializeField] float charSpeed;
        private TextMeshProUGUI messageText;
        private int messageLength { get => messageText.text.Length; }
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

        public void SetMessage(string msg, float hideIn = 5f)
        {
            if (messageText.text != "")
            {
                StopAllCoroutines();
                messageText.text = "";
            }
            StartCoroutine(ShowMessage(msg, hideIn));
        }
        IEnumerator ShowMessage(string msg, float hideIn)
        {
            while (messageText.text != msg)
            {
                for (int i = 0; i < msg.Length; i++)
                {
                    messageText.text = messageText.text + msg[i];
                    yield return new WaitForSeconds(charSpeed);
                }
            }
            yield return new WaitForSeconds(hideIn);
            StartCoroutine(nameof(HideMessageOverTime));
        }
        IEnumerator HideMessageOverTime()
        {
            while (messageText.text != "")
            {
                for (int i = 0; i < messageLength; i++)
                {
                    messageText.text = messageText.text.Remove(messageLength - 1);
                    yield return new WaitForSeconds(charSpeed);
                }
            }
        }
        public void HideMessage()
        {
            messageText.text = "";
        }
    }
}
