using UnityEngine;
using UnityEngine.SceneManagement;
using MetroidDX.Data;
namespace MetroidDX.Game.UI
{
    public class SettingsMenu : MonoBehaviour
    {
        public static SettingsMenu instance;
        [SerializeField] GameObject[] keyBindingMenus;
        [SerializeField] GameObject audioMenu, videoMenu, optionsMenu;
        private Pause pauseRef;
        private void Awake()
        {
            instance = this;
        }
        public void DisableAudioMenu()
        {
            audioMenu.SetActive(false);
            Enable();
        }
        public void DisableOptions()
        {
            optionsMenu.SetActive(false);
        }
        public void DisableVideoMenu()
        {
            videoMenu.SetActive(false);
            Enable();
        }
        public void DisableKeyBindingMenu()
        {
            foreach (GameObject menu in keyBindingMenus)
                menu.SetActive(false);

            Enable();
        }
        public void Enable()
        {
            optionsMenu.SetActive(true);
            MenuHandler.current.NavigationMenu = NavigationMenu.Options;
        }
        #region UI
        public void SetAudioCurrentMenu() => MenuHandler.current.NavigationMenu = NavigationMenu.Audio;
        public void SetVideoCurrentMenu() => MenuHandler.current.NavigationMenu = NavigationMenu.Video;
        public void SetOptionsCurrentMenu() => MenuHandler.current.NavigationMenu = NavigationMenu.Options;
        public void SetKeyBindingCurrentMenu() => MenuHandler.current.NavigationMenu = NavigationMenu.KeyBinding;
        public void SetPauseMenu() => MenuHandler.current.NavigationMenu = NavigationMenu.Pause;
        public void SetMainMenu() => MenuHandler.current.NavigationMenu = NavigationMenu.Main;
        #endregion
        public void Back()
        {
            if (SceneManager.GetActiveScene().buildIndex == 0)
            {
                SetMainMenu();
                gameObject.GetChild(0).SetActive(false);
                MainMenu.current.Enable();
            }
            else
            {
                SetPauseMenu();
                if (pauseRef == null)
                    pauseRef = GameObject.FindObjectOfType<Pause>();
                pauseRef.gameObject.GetChild(0).SetActive(true);
                gameObject.GetChild(0).SetActive(false);
                Pause.current.Enable();
            }
        }
    }

}