using System.Collections;
using System.Collections.Generic;
using MetroidDX.GameInput;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MetroidDX.Game.UI
{
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] MainMenuInput mainMenuInput;
        [SerializeField] Slots slotsReference;
        [SerializeField] GameObject slotsPanel, slotShow, eraseConfirmText, slotOptionsPanel;
        [SerializeField] Button eraseButton, continueButton;
        [SerializeField] TMPro.TextMeshProUGUI continueTextComponent, confirmDeletionTextComponent;
        private int slotToDelete;
        private Transform originalParent;
        Vector3 originalPosition;
        private Transform slotToEraseRef;
        public bool isConfirmingDeletion { get; private set; }
        private void Start()
        {
            Application.targetFrameRate = 45;

        }
        public void Button_CopySlot(RectTransform slotToErase)
        {
            if (slotToErase.name.Contains("1"))
                slotToErase.GetComponent<EventSystemFirstSelected>().enabled = false;
            slotToErase.GetComponent<Button>().enabled = false;
            slotToErase.GetComponent<EventTrigger>().enabled = false;
            originalParent = slotToErase.parent;
            slotToEraseRef = slotToErase;
            originalPosition = slotToErase.position;
            slotToErase.SetParent(slotShow.GetComponent<RectTransform>());
            slotToErase.transform.position = slotToErase.parent.position;
        }
        public void Button_EnableSlotOptionsPanel(int slotIndex)
        {
            slotsReference.slotIndex = slotIndex;
            bool hasData = slotsReference.SlotHasData(slotIndex);
            eraseButton.interactable = hasData;
            continueTextComponent.text = hasData ? "Continue" : "New game";
            slotToDelete = slotIndex;
            slotsPanel.SetActive(false);
            slotOptionsPanel.SetActive(true);
            mainMenuInput.currentMenu = MainMenuInput.CurrentMenu.InSlot;
        }
        public void Button_BackFromSlotOptionPanel()
        {
            slotToEraseRef.SetParent(originalParent);
            slotToEraseRef.position = originalPosition;
            slotToEraseRef.GetComponent<Button>().enabled = true;
            if (slotToEraseRef.name.Contains("1"))
                slotToEraseRef.GetComponent<EventSystemFirstSelected>().enabled = true;

            slotToEraseRef.GetComponent<EventTrigger>().enabled = true;
            eraseConfirmText.SetActive(false);
            isConfirmingDeletion = false;
            slotsPanel.SetActive(true);
            slotOptionsPanel.SetActive(false);
            mainMenuInput.currentMenu = MainMenuInput.CurrentMenu.SlotsPanel;
        }
        public void Button_Erase()
        {
            if (!isConfirmingDeletion)
            {
                isConfirmingDeletion = true;
                eraseConfirmText.SetActive(true);
                Invoke("CancelDeletion", 3);
                return;
            }

            eraseConfirmText.SetActive(false);
            slotsReference.DeleteGameSlotData(slotToDelete);
            eraseButton.interactable = false;
            continueTextComponent.text = "New game";
            EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
        }
        public void CancelDeletion()
        {
            eraseConfirmText.SetActive(false);
            isConfirmingDeletion = false;
        }
    }
}
