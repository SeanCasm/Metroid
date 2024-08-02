using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
namespace MetroidDX.Game.UI
{
    public class SettingsMenu : MonoBehaviour
    {
        [SerializeField] UnityEvent OnBackButtonPressed;
        [SerializeField] GameObject optionsMenu, audioPanel;
        [SerializeField] Button resetButton, backButton;
        public void UpdateBackButtonSelectionOnDown(Button newButton)
        {
            Navigation buttonNav = backButton.navigation;
            buttonNav.selectOnDown = newButton;
            backButton.navigation = buttonNav;
        }
        public void UpdateResetButtonSelectionOnUp(Selectable selectable)
        {
            Navigation buttonNav = resetButton.navigation;
            buttonNav.selectOnUp = selectable;
            resetButton.navigation = buttonNav;
        }
        public void BackToDefaultMenu()
        {
            OnBackButtonPressed?.Invoke();
            EnableDefaultMenu();
        }
        public void DisableOptions()
        {
            optionsMenu.SetActive(false);
        }
        public void DisableAll()
        {
            OnBackButtonPressed?.Invoke();
        }
        public void EnableDefaultMenu()
        {
            optionsMenu.SetActive(true);
            audioPanel.SetActive(true);
            SetOptionsCurrentMenu();
        }
        #region UI
        public void SetAudioCurrentMenu() => MenuHandler.current.NavigationMenu = NavigationMenu.Audio;
        public void SetVideoCurrentMenu() => MenuHandler.current.NavigationMenu = NavigationMenu.Video;
        public void SetOptionsCurrentMenu() => MenuHandler.current.NavigationMenu = NavigationMenu.Options;
        public void SetKeyBindingCurrentMenu() => MenuHandler.current.NavigationMenu = NavigationMenu.KeyBinding;
        public void SetPauseMenu() => MenuHandler.current.NavigationMenu = NavigationMenu.Pause;
        public void SetMainMenu() => MenuHandler.current.NavigationMenu = NavigationMenu.Main;
        #endregion
        public void BackToMainMenu()
        {
            SetMainMenu();
            DisableOptions();
            MainMenu.current.Enable();
        }
        public void BackToPauseMenu()
        {
            SetPauseMenu();
            DisableOptions();
        }
    }
}