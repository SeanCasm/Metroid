using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using MetroidDX.Game.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using static Metroid;
namespace MetroidDX.GameInput
{
    public class MainMenuInput : MonoBehaviour, IMainMenuActions
    {
        [SerializeField] MainMenu mainMenu;
        private void OnEnable()
        {
            BaseGameInput.current.inputClass.MainMenu.Enable();
            BaseGameInput.current.inputClass.MainMenu.SetCallbacks(this);
        }
        private void OnDisable()
        {
            BaseGameInput.current.inputClass.MainMenu.Disable();
            BaseGameInput.current.inputClass.MainMenu.SetCallbacks(null);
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
