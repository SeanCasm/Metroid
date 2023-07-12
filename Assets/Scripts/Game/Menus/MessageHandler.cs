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
        [Tooltip("Amount of speed for characters to be printed in UI message")]
        [SerializeField] float charSpeed;
        private Animator animator;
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

        public void SetMessage(string msg, float hideIn = 5f, Sprite sprite = null)
        {
            StopAllCoroutines();
            panelText.text = "";
            StartCoroutine(ShowMessage(msg, hideIn, sprite));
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
                    yield return new WaitForSeconds(charSpeed);
                }
            }
            yield return new WaitForSeconds(hideIn);
            animator.SetTrigger("End");
            HideMessage();
        }
        public void HideMessage()
        {
            panelText.text = "";
        }
    }
}
