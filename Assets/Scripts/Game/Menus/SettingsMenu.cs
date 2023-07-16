using MetroidDX.GameInput;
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
            if (instance == null || (instance != null && SceneManager.GetActiveScene().buildIndex == 0))
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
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
            RuntimeData.instance.navigationMenu = NavigationMenu.Options;
        }
        #region UI
        public void SetAudioCurrentMenu() => RuntimeData.instance.navigationMenu = NavigationMenu.Audio;
        public void SetVideoCurrentMenu() => RuntimeData.instance.navigationMenu = NavigationMenu.Video;
        public void SetOptionsCurrentMenu() => RuntimeData.instance.navigationMenu = NavigationMenu.Options;
        public void SetKeyBindingCurrentMenu() => RuntimeData.instance.navigationMenu = NavigationMenu.KeyBinding;
        public void SetMainCurrentMenu() => RuntimeData.instance.navigationMenu = NavigationMenu.Pause;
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