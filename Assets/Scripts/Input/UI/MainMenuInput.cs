using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using MetroidDX.Game.UI;
using UnityEngine;
using UnityEngine.InputSystem;
namespace MetroidDX.GameInput
{
    public class MainMenuInput : MonoBehaviour
    {
        [SerializeField] MainMenu mainMenu;
        InputActionMap am;
        private void OnEnable()
        {
            am = BaseGameInput.current.GetActionMap("MainMenu");
            am.Enable();
            am.FindAction("Cancel").started += OnCancel;
        }
        private void OnDisable()
        {
            am.Disable();
            am.Disable();
            am.FindAction("Cancel").started -= OnCancel;
        }
        public void OnCancel(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                switch (DataHandler.navigationMenu)
                {
                    case NavigationMenu.InSlot:
                        if (!mainMenu.isConfirmingDeletion)
                            mainMenu.Button_BackFromSlotOptionPanel();
                        else
                            mainMenu.CancelDeletion();
                        break;
                    case NavigationMenu.Options:
                        SettingsMenu.instance.DisableOptions();
                        mainMenu.Enable();
                        DataHandler.navigationMenu = NavigationMenu.Main;
                        break;
                    case NavigationMenu.Audio:
                        SettingsMenu.instance.DisableAudioMenu();
                        break;
                    case NavigationMenu.Video:
                        SettingsMenu.instance.DisableVideoMenu();
                        break;
                    case NavigationMenu.KeyBinding:
                        SettingsMenu.instance.DisableKeyBindingMenu();
                        break;
                }
            }
        }

    }

}
