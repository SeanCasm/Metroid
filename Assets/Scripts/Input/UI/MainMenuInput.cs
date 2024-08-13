using MetroidDX.Game.UI;
using UnityEngine;
using UnityEngine.InputSystem;
namespace MetroidDX.GameInput
{
    public class MainMenuInput : MonoBehaviour
    {
        [SerializeField] SettingsMenu settingsMenu;
        [SerializeField] MainMenu mainMenu;
        [SerializeField] BaseGameInput baseGameInput;
        [SerializeField] UnityEngine.Events.UnityEvent onDifficultBack;
        InputActionMap am;
        private void OnEnable()
        {
            am = baseGameInput.GetActionMap("MainMenu");
            am.Enable();
            am.FindAction("Cancel").started += OnCancel;
        }
        private void OnDisable()
        {
            am.Disable();
            am.FindAction("Cancel").started -= OnCancel;
        }
        public void OnCancel(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                MenuHandler.current.PlayBackAudio();
                switch (MenuHandler.current.NavigationMenu)
                {
                    case NavigationMenu.InSlot:
                        if (!mainMenu.isConfirmingDeletion)
                            mainMenu.Button_BackFromSlotOptionPanel();
                        else
                            mainMenu.CancelDeletion();
                        break;
                    case NavigationMenu.Options:
                        BackToMain();
                        break;
                    case NavigationMenu.Audio:
                        settingsMenu.DisableAll();
                        BackToMain();
                        break;
                    case NavigationMenu.Video:
                        settingsMenu.DisableAll();
                        BackToMain();
                        break;
                    case NavigationMenu.KeyBinding:
                        settingsMenu.DisableAll();
                        BackToMain();
                        break;
                    case NavigationMenu.ChooseDifficult:
                        MenuHandler.current.NavigationMenu = NavigationMenu.InSlot;
                        onDifficultBack?.Invoke();
                        break;
                }
            }
            void BackToMain()
            {
                settingsMenu.DisableOptions();
                MenuHandler.current.NavigationMenu = NavigationMenu.Main;
                mainMenu.Enable();
            }
        }

    }

}
