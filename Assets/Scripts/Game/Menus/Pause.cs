using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static Metroid;
using MetroidDX.GameInput;
using MetroidDX.Game.UI.Animations;
using MetroidDX.Audio;
using MetroidDX.Data;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace MetroidDX.Game.UI
{
    public class Pause : MonoBehaviour, IPauseActions
    {
        #region Properties
        [SerializeField] UnityEvent<bool> onPause;
        [SerializeField] UnityEvent backToMain;
        [SerializeField] UnityEvent<bool> onPlayerMenuPause;
        [SerializeField] UnityEvent minimapPress, inventoryPress;
        [SerializeField] UnityEvent backFromMenu, backFromItemMenu;
        [SerializeField] ButtonUtilities buttonEssentials;
        public CurrentMenu currentMenu { get; set; } = CurrentMenu.None;
        public PauseType pauseType { get; set; } = PauseType.None;
        public static System.Action<bool> onGamePause;
        #endregion
        #region Unity Methods
        private void OnEnable()
        {
            PauseInput.instance.EnableAndSetCallbacks(this);
        }

        #endregion
        #region Main pause
        void IPauseActions.OnPause(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (Time.timeScale == 0 && DataHandler.navigationMenu == NavigationMenu.Pause)
                    Resume();
                else if (DataHandler.navigationMenu == NavigationMenu.None && currentMenu == CurrentMenu.None)
                    SetPause();
            }
        }
        private void SetPause()
        {
            Time.timeScale = 0;
            pauseType = PauseType.Main;
            DataHandler.navigationMenu = NavigationMenu.Pause;
            onPause.Invoke(true);
            AudioListener.pause = true;
            GlobalMusic.current.HalfVolume();
            HandCannonInput.instance.Disable();
        }
        public void BackToMainMenu()
        {
            Time.timeScale = 1;
            DataHandler.navigationMenu = NavigationMenu.None;
            pauseType = PauseType.None;
            AudioListener.pause = false;
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            PauseInput.instance.Disable();
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                GlobalMusic.current.Stop();
                SceneHandler.current.BackToMainMenu();
            });
        }
        /// <summary>
        /// Also called in button onclick
        /// </summary>
        public void Resume()
        {
            Time.timeScale = 1;
            DataHandler.navigationMenu = NavigationMenu.None;
            pauseType = PauseType.None;
            AudioListener.pause = false;
            onPause.Invoke(false);
            PlayerControllerInput.instance.InvokeUnscaledActions();
            GlobalMusic.current.RestoreVolume();
            HandCannonInput.instance.Enable();
            PauseInput.instance.SetPauseMenu(false);
            pauseType = PauseType.None;
        }
        public void Options()
        {
            SettingsMenu.instance.Enable();
            PauseInput.instance.SetActivePause(false);
        }
        public void QuitGame()
        {
            Application.Quit();
        }

        private void MainPauseNavigation()
        {
            switch (DataHandler.navigationMenu)
            {
                case NavigationMenu.Pause:
                    Resume();
                    break;
                case NavigationMenu.Options:
                    backToMain.Invoke();
                    SettingsMenu.instance.DisableOptions();
                    DataHandler.navigationMenu = NavigationMenu.Pause;
                    PauseInput.instance.SetActivePause(true);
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
        #endregion
        #region Menu pause
        public void OnCancel(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (pauseType == PauseType.Main)
                    MainPauseNavigation();
                else
                {
                    print(currentMenu);
                    switch (currentMenu)
                    {
                        case CurrentMenu.Selection:
                            backFromMenu?.Invoke();
                            ResumeFromMenu();
                            break;
                        case CurrentMenu.Item:
                            backFromItemMenu?.Invoke();
                            currentMenu = CurrentMenu.Selection;
                            break;
                    }
                }
            }
        }
        public void OnAD(InputAction.CallbackContext context)
        {
            float dir = context.ReadValue<float>();
            if (context.started && currentMenu == CurrentMenu.Selection)
            {
                if (dir > 0)
                    EnableMinimap();
                else if (dir < 0)
                    EnableInventory();
            }
        }

        public void OnMenu(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (Time.timeScale == 1 && currentMenu == CurrentMenu.None)
                {
                    pauseType = PauseType.Menu;
                    OpenSelection();
                }
                else if (Time.timeScale == 0 && currentMenu == CurrentMenu.Selection)
                {
                    ResumeFromMenu();
                }
            }

        }
        private void OpenSelection()
        {
            currentMenu = CurrentMenu.Selection;
            PauseInput.instance.SetPauseMenu(true);
            onPlayerMenuPause?.Invoke(true);
            Time.timeScale = 0;
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            GlobalMusic.current.HalfVolume();
        }
        private void ResumeFromMenu()
        {
            onPlayerMenuPause.Invoke(false);
            Time.timeScale = 1;
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
            GlobalMusic.current.RestoreVolume();
            PauseInput.instance.SetPauseMenu(false);
            currentMenu = CurrentMenu.None;
            pauseType = PauseType.None;
        }
        public void FirstSelectItem()
        {
            foreach (KeyValuePair<int, ButtonItem> e in buttonEssentials.buttons)
            {
                if (e.Value.gameObject.activeSelf)
                {
                    Button firstItem = e.Value.GetComponent<Button>();
                    firstItem.Select();
                    EventSystem.current.SetSelectedGameObject(firstItem.gameObject);
                    break;
                }
            }
        }
        public void EnableInputFromMap()
        {
            currentMenu = CurrentMenu.Selection;
            PauseInput.instance.Enable(true);
        }

        public void EnableMinimap()
        {
            minimapPress?.Invoke();
            currentMenu = CurrentMenu.Map;
            PauseInput.instance.SetPauseMenu(false);
        }
        /// <summary>
        /// Called in android button press
        /// </summary>
        public void EnableInventory()
        {
            inventoryPress?.Invoke();
            currentMenu = CurrentMenu.Item;
            FirstSelectItem();
        }
        #endregion
    }
    public enum PauseType
    {
        None, Main, Menu
    }
    public enum CurrentMenu
    {
        Selection, Item, Map, None
    }
}