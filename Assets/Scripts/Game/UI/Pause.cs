using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using MetroidDX.GameInput;
using MetroidDX.Game.UI.Animations;
using MetroidDX.Audio;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using MetroidDX.Events;

namespace MetroidDX.Game.UI
{
    public class Pause : MonoBehaviour
    {
        #region Properties
        [SerializeField] UnityEvent<bool> onPause;
        [SerializeField] UnityEvent backToMain;
        [SerializeField] UnityEvent<bool> onPlayerMenuPause;
        [SerializeField] UnityEvent minimapPress, inventoryPress, notesPress, missionPress;
        [SerializeField] UnityEvent backFromMenu, backFromItemMenu, backFromNotes, backFromTasks, backFromMap;
        [SerializeField] ItemMenu buttonEssentials;
        [SerializeField] MetroidDX.Game.Scenes.GameScene gameScene;
        [SerializeField] SettingsMenu settingsMenu;
        [SerializeField] HandCannonInput handCannonInput;
        [SerializeField] PlayerControllerInput playerInput;
        [SerializeField] BaseGameInput baseGameInput;
        public CurrentMenu currentMenu { get; set; } = CurrentMenu.None;
        public PauseType pauseType { get; set; } = PauseType.None;
        InputActionMap pauseActions;
        #endregion
        #region Unity Methods
        private void OnEnable()
        {
            pauseActions = baseGameInput.GetActionMap("Pause");
            pauseActions.FindAction("Pause").started += OnPause;
            pauseActions.FindAction("Cancel").started += OnCancel;
            pauseActions.FindAction("Menu").started += OnMenu;
        }
        private void OnDisable()
        {
            pauseActions.FindAction("Pause").started -= OnPause;
            pauseActions.FindAction("Cancel").started -= OnCancel;
            pauseActions.FindAction("Menu").started -= OnMenu;
            pauseActions.Dispose();
        }
        #endregion

        #region Main pause
        void OnPause(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (Time.timeScale == 0 && MenuHandler.current.NavigationMenu == NavigationMenu.Pause)
                    Resume();
                else if (MenuHandler.current.NavigationMenu == NavigationMenu.None && currentMenu == CurrentMenu.None)
                    PauseGameDefault();
            }
        }
        public void SetActivePause(bool active)
        {
            if (active)
                pauseActions.FindAction("Pause").Enable();
            else
                pauseActions.FindAction("Pause").Disable();
        }
        public void Disable()
        {
            pauseActions.Disable();
        }
        public void Enable(bool enableAD = false)
        {
            pauseActions.Enable();
        }
        private void PauseGameDefault()
        {
            MenuHandler.current.NavigationMenu = NavigationMenu.Pause;
            onPause.Invoke(true);
            PauseGame(PauseType.Main);
        }
        public void PauseGame(PauseType pauseType)
        {
            this.pauseType = pauseType;
            Time.timeScale = 0;
            GameplayMusic.current.HalfVolume();
            GlobalSounds.current.Mute();
            handCannonInput.Disable();
        }
        public void PauseInputs()
        {
            playerInput.Disable();
            handCannonInput.Disable();
            Disable();
        }
        public void BackToMainMenu()
        {
            Time.timeScale = 1;
            MenuHandler.current.NavigationMenu = NavigationMenu.None;
            pauseType = PauseType.None;
            playerInput.Disable();
            handCannonInput.Disable();
            Disable();
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                GlobalSounds.current.Unmute();
                GameplayMusic.current.RestoreVolume();
                GameplayMusic.current.Stop();
                AudioListener.pause = false;
                gameScene.BackToMainMenu();
            });
        }
        /// <summary>
        /// Also called in button onclick
        /// </summary>
        public void Resume()
        {
            currentMenu = CurrentMenu.None;
            pauseType = PauseType.None;
            Time.timeScale = 1;
            MenuHandler.current.NavigationMenu = NavigationMenu.None;
            AudioListener.pause = false;
            onPause.Invoke(false);
            playerInput.InvokeUnscaledActions();
            GameplayMusic.current.RestoreVolume();
            GlobalSounds.current.Unmute();
            handCannonInput.Enable();
        }
        public void OpenNotes()
        {
            currentMenu = CurrentMenu.Notes;
            notesPress?.Invoke();
        }
        public void Options()
        {
            settingsMenu.EnableDefaultMenu();
            SetActivePause(false);
        }
        public void QuitGame()
        {
            Application.Quit();
        }

        private void MainPauseNavigation()
        {
            switch (MenuHandler.current.NavigationMenu)
            {
                case NavigationMenu.Pause:
                    Resume();
                    break;
                case NavigationMenu.Options:
                    Back();
                    break;
                case NavigationMenu.Audio:
                    settingsMenu.DisableAll();
                    Back();
                    break;
                case NavigationMenu.Video:
                    settingsMenu.DisableAll();
                    Back();
                    break;
                case NavigationMenu.KeyBinding:
                    settingsMenu.DisableAll();
                    Back();
                    break;
            }
            void Back()
            {
                backToMain.Invoke();
                settingsMenu.DisableOptions();
                MenuHandler.current.NavigationMenu = NavigationMenu.Pause;
                SetActivePause(true);
            }
        }
        #endregion
        #region Menu pause
        public void OnCancel(InputAction.CallbackContext context)
        {
            if (pauseType == PauseType.Main)
            {
                MainPauseNavigation();
                return;
            }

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
                case CurrentMenu.Tasks:
                    backFromTasks?.Invoke();
                    currentMenu = CurrentMenu.Selection;
                    break;
                case CurrentMenu.Notes:
                    backFromNotes?.Invoke();
                    currentMenu = CurrentMenu.Selection;
                    break;
                case CurrentMenu.Map:
                    backFromMap?.Invoke();
                    break;
            }
        }

        public void OnMenu(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (Time.timeScale == 1 && currentMenu == CurrentMenu.None)
                    OpenSelection();
                else if (Time.timeScale == 0 && currentMenu == CurrentMenu.Selection)
                    ResumeFromMenu();
            }

        }
        private void OpenSelection()
        {
            currentMenu = CurrentMenu.Selection;
            onPlayerMenuPause?.Invoke(true);
            PauseGame(PauseType.Menu);
        }
        private void ResumeFromMenu()
        {
            onPlayerMenuPause.Invoke(false);
            Resume();
        }
        public void FirstSelectItemNote()
        {

        }

        public void FirstSelectItem()
        {
            foreach (var item in buttonEssentials.buttons)
            {
                if (item.Value.gameObject.activeSelf)
                {
                    Button firstItem = item.Value.GetComponent<Button>();
                    firstItem.Select();
                    EventSystem.current.SetSelectedGameObject(firstItem.gameObject);
                    break;
                }
            }
        }
        public void EnableInputFromMap()
        {
            currentMenu = CurrentMenu.Selection;
            Enable(true);
        }
        public void EnableMission()
        {
            currentMenu = CurrentMenu.Tasks;
            missionPress?.Invoke();
        }
        public void EnableNotes()
        {
            currentMenu = CurrentMenu.Notes;
            notesPress?.Invoke();
        }

        public void EnableMinimap()
        {
            minimapPress?.Invoke();
            currentMenu = CurrentMenu.Map;
        }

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
        Selection, Item, Map, Tasks, Notes, None
    }
}