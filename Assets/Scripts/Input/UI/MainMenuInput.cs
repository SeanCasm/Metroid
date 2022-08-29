using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using static Metroid;
namespace MetroidDX.GameInput
{
    public class MainMenuInput : MonoBehaviour, IMainMenuActions
    {
        [SerializeField] MainMenu mainMenu;
        public CurrentMenu currentMenu { get; set; } = CurrentMenu.SlotsPanel;
        private void OnEnable()
        {
            BaseGameInput.inputClass.MainMenu.Enable();
            BaseGameInput.inputClass.MainMenu.SetCallbacks(this);
        }
        private void OnDisable()
        {
            BaseGameInput.inputClass.MainMenu.Disable();
            BaseGameInput.inputClass.MainMenu.SetCallbacks(null);
        }
        public void OnCancel(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (currentMenu == CurrentMenu.InSlot && !mainMenu.isConfirmingDeletion)
                {
                    mainMenu.Button_BackFromSlotOptionPanel();
                }
                else if (currentMenu == CurrentMenu.InSlot && mainMenu.isConfirmingDeletion)
                {
                    mainMenu.CancelDeletion();
                }
            }
        }
        public enum CurrentMenu
        {
            SlotsPanel, InSlot
        }
    }

}
