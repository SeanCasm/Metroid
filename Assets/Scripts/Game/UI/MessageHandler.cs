using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using MetroidDX.Events;
using UnityEngine.UI;
using MetroidDX.Scriptables;
using UnityEngine.InputSystem;
using MetroidDX.GameInput;

namespace MetroidDX.Game.UI
{
    public class MessageHandler : MonoBehaviour
    {
        public static MessageHandler instance;

        [SerializeField] TextMeshProUGUI panelText;
        [SerializeField] Image itemIcon;
        [SerializeField] Sprite defaultIcon;
        [SerializeField] GameObject infoMsg, grabImage;
        [Tooltip("Amount of speed for characters to be printed in UI message")]
        [SerializeField] float charSpeed;
        [SerializeField] NotesMenu notesMenu;
        [SerializeField] Pause pause;
        [SerializeField] BaseGameInput baseGameInput;
        InputActionMap messageInputAction;
        private Animator animator;
        ItemInfo itemCollected;
        bool infoAvailable;
        private Coroutine currentMessage;
        private void OnEnable()
        {
            PlayerEvents.current.OnPlayerDeathStart += HideMessage;
            messageInputAction = baseGameInput.GetActionMap("Message");
            messageInputAction.FindAction("Submit").started += OnSubmit;
            messageInputAction.Enable();
        }
        private void OnDisable()
        {
            PlayerEvents.current.OnPlayerDeathStart -= HideMessage;
            messageInputAction.FindAction("Submit").started -= OnSubmit;
            messageInputAction.Disable();
        }
        private void Start()
        {
            instance = this;
            animator = GetComponent<Animator>();
        }
        void OnSubmit(InputAction.CallbackContext context)
        {
            if (Time.timeScale == 1 && infoAvailable)
                OpenMoreInfo(itemCollected);
        }
        public void SetMessage(string msg, float hideIn = 5f, bool showInfoInput = true)
        {
            SetupPanel(showInfoInput);
            currentMessage = StartCoroutine(ShowMessage(msg, hideIn));
        }
        public void SetMessage(string msg, Sprite icon, float hideIn = 5f, bool showInfoInput = true)
        {
            if (!icon)
                icon = defaultIcon;
            SetupPanel(showInfoInput);
            currentMessage = StartCoroutine(ShowMessage(msg, icon, hideIn));
        }
        public void SetMessage(ItemInfo item, float hideIn = 5f, bool showInfoInput = true)
        {
            itemCollected = item;
            SetupPanel(showInfoInput);
            currentMessage = StartCoroutine(ShowMessage(item.ItemName, item.Icon, hideIn));
        }
        void OpenMoreInfo(ItemInfo item)
        {
            infoAvailable = false;
            pause.PauseGame(PauseType.Menu);
            pause.OpenNotes();
            notesMenu.ShowItem(item);
            animator.Rebind();
            StopAllCoroutines();
        }
        void SetupPanel(bool showInfoInput)
        {
            infoAvailable = showInfoInput;
            grabImage.SetActive(showInfoInput);
            infoMsg.SetActive(showInfoInput);
            itemIcon.sprite = null;
            panelText.text = "";
            animator.Rebind();
            if (currentMessage != null)
                StopCoroutine(currentMessage);
        }
        IEnumerator ShowMessage(string msg, Sprite icon, float hideIn)
        {
            animator.SetTrigger("Start");
            itemIcon.sprite = icon;
            while (panelText.text != msg)
            {
                for (int i = 0; i < msg.Length; i++)
                {
                    panelText.text += msg[i];
                    yield return new WaitForSecondsRealtime(charSpeed);
                }
            }
            yield return new WaitForSecondsRealtime(hideIn);
            animator.SetTrigger("End");
            infoAvailable = false;
        }
        IEnumerator ShowMessage(string msg, float hideIn)
        {
            animator.SetTrigger("Start");
            while (panelText.text != msg)
            {
                for (int i = 0; i < msg.Length; i++)
                {
                    panelText.text += msg[i];
                    yield return new WaitForSecondsRealtime(charSpeed);
                }
            }
            yield return new WaitForSecondsRealtime(hideIn);
            animator.SetTrigger("End");
            infoAvailable = false;
            itemCollected = null;
        }
        public void HideMessage()
        {
            // Destroy(animator.gameObject);
        }
    }
}
