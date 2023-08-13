using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using MetroidDX.Events;
using UnityEngine.UI;

namespace MetroidDX.Game.UI
{
    public class MessageHandler : MonoBehaviour
    {
        public static MessageHandler instance;

        [SerializeField] TextMeshProUGUI panelText;
        [SerializeField] Image itemIcon;
        [SerializeField] Sprite defaultIcon;
        [SerializeField] GameObject infoMsg, grabImage;
        [SerializeField] Pause pause;
        [Tooltip("Amount of speed for characters to be printed in UI message")]
        [SerializeField] float charSpeed;
        private Animator animator;
        public bool infoAvailable { get; private set; }
        public string itemName { get; private set; }
        private Coroutine currentMessage;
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
            animator = GetComponent<Animator>();
        }

        public void SetMessage(string msg, float hideIn = 5f, Sprite sprite = null, bool showInfoInput = true)
        {
            if (!sprite)
                sprite = defaultIcon;
            infoAvailable = true;
            itemName = msg;
            grabImage.SetActive(showInfoInput);
            infoMsg.SetActive(showInfoInput);
            HideMessage();
            animator.Rebind();
            if (currentMessage != null)
                StopCoroutine(currentMessage);
            currentMessage = StartCoroutine(ShowMessage(msg, hideIn, sprite));
        }
        IEnumerator ShowMessage(string msg, float hideIn, Sprite sprite)
        {
            animator.SetTrigger("Start");
            itemIcon.sprite = sprite;
            while (panelText.text != msg)
            {
                for (int i = 0; i < msg.Length; i++)
                {
                    panelText.text = panelText.text + msg[i];
                    yield return new WaitForSecondsRealtime(charSpeed);
                }
            }
            yield return new WaitForSecondsRealtime(hideIn);
            animator.SetTrigger("End");
            infoAvailable = false;
        }
        public void HideMessage()
        {
            panelText.text = "";
            itemIcon.sprite = null;
        }
    }
}
