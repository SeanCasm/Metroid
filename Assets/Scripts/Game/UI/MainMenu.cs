using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using MetroidDX.Game.UI.Animations;
using TMPro;

namespace MetroidDX.Game.UI
{
    public class MainMenu : MonoBehaviour
    {
        public static MainMenu current;
        [SerializeField] Slots slotsReference;
        [SerializeField] GameObject slotsPanel, slotShow, eraseConfirmText, slotOptionsPanel;
        [SerializeField] Button eraseButton, continueButton;
        [SerializeField] TMPro.TextMeshProUGUI continueTextComponent;
        private int slotToDelete;
        private GameObject slotToEraseRef, copy;
        public bool isConfirmingDeletion { get; private set; }
        private void Start()
        {
            current = this;
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Application.targetFrameRate = 60;
            MenuHandler.current.NavigationMenu = NavigationMenu.Main;
            FadeAnimationCanvas.instance.StartFadeOut();
        }
        public void Enable()
        {
            gameObject.SetActive(true);
        }
        public void Button_CopySlot(GameObject slotToErase)
        {
            if (slotToErase.name.Contains("1"))
                slotToErase.GetComponent<FirstSelect>().enabled = false;
            GameObject copy = Instantiate(slotToErase);
            Destroy(copy.GetComponent<Button>());
            slotToEraseRef = slotToErase;
            slotToErase.SetActive(false);
            var t = copy.GetComponent<RectTransform>();
            copy.transform.SetParent(slotShow.GetComponent<RectTransform>());
            t.anchorMax = Vector2.one * .5f;
            t.anchorMin = Vector2.one * .5f;
            copy.transform.localPosition = Vector3.zero;
            copy.GetComponent<Button>().interactable = false;
            this.copy = copy;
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
            MenuHandler.current.NavigationMenu = NavigationMenu.InSlot;
        }
        public void Button_BackFromSlotOptionPanel()
        {
            Destroy(copy);
            if (slotToEraseRef.name.Contains("1"))
                slotToEraseRef.GetComponent<FirstSelect>().enabled = true;
            slotToEraseRef.SetActive(true);
            eraseConfirmText.SetActive(false);
            isConfirmingDeletion = false;
            slotsPanel.SetActive(true);
            slotOptionsPanel.SetActive(false);
            MenuHandler.current.NavigationMenu = NavigationMenu.SlotsPanel;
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
            HideButtonCopyContent();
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
        private void HideButtonCopyContent()
        {
            copy.GetChild(0).SetActive(false);
            copy.GetChild(1).GetComponent<TextMeshProUGUI>().text = "00:00:00.00";
            copy.GetChild(3).SetActive(false);
            copy.GetChild(4).SetActive(false);
        }
    }
}
