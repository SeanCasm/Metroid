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
            RuntimeData.instance.NavigationMenu = NavigationMenu.Options;
        }
        #region UI
        public void SetAudioCurrentMenu() => RuntimeData.instance.NavigationMenu = NavigationMenu.Audio;
        public void SetVideoCurrentMenu() => RuntimeData.instance.NavigationMenu = NavigationMenu.Video;
        public void SetOptionsCurrentMenu() => RuntimeData.instance.NavigationMenu = NavigationMenu.Options;
        public void SetKeyBindingCurrentMenu() => RuntimeData.instance.NavigationMenu = NavigationMenu.KeyBinding;
        public void SetMainCurrentMenu() => RuntimeData.instance.NavigationMenu = NavigationMenu.Pause;
        #endregion
        public void Back()
        {
            SetMainCurrentMenu();
            if (SceneManager.GetActiveScene().buildIndex == 0)
            {
                gameObject.GetChild(0).SetActive(false);
                MainMenu.current.Enable();
            }
            else
            {
                if (pauseRef == null)
                    pauseRef = GameObject.FindObjectOfType<Pause>();
                pauseRef.gameObject.GetChild(0).SetActive(true);
                gameObject.GetChild(0).SetActive(false);
                Pause.current.Enable();
            }
        }
    }

}