using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using MetroidDX.GameInput;
using MetroidDX.Game.UI.Animations;
using MetroidDX.Audio;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace MetroidDX.Game.UI
{
    public class Pause : MonoBehaviour
    {
        #region Properties
        public static Pause current;
        [SerializeField] UnityEvent<bool> onPause;
        [SerializeField] UnityEvent backToMain;
        [SerializeField] UnityEvent<bool> onPlayerMenuPause;
        [SerializeField] UnityEvent minimapPress, inventoryPress, notesPress, missionPress;
        [SerializeField] UnityEvent backFromMenu, backFromItemMenu, backFromNotes, backFromTasks;
        [SerializeField] ButtonUtilities buttonEssentials;
        [SerializeField] MessageHandler messageHandler;
        [SerializeField] MetroidDX.Game.Scenes.GameScene gameScene;
        [SerializeField] SettingsMenu settingsMenu;
        public CurrentMenu currentMenu { get; set; } = CurrentMenu.None;
        public PauseType pauseType { get; set; } = PauseType.None;
        InputActionMap pauseActions;
        #endregion
        #region Unity Methods
        private void Awake()
        {
            current = this;
        }
        private void OnEnable()
        {
            pauseActions = BaseGameInput.current.GetActionMap("Pause");
            pauseActions.FindAction("Pause").started += OnPause;
            pauseActions.FindAction("Cancel").started += OnCancel;
            pauseActions.FindAction("Navigation").started += OnNavigation;
            pauseActions.FindAction("Menu").started += OnMenu;
            pauseActions.FindAction("Submit").started += OnSubmit;
            Enable();
        }
        private void OnDisable()
        {
            pauseActions.FindAction("Pause").started -= OnPause;
            pauseActions.FindAction("Cancel").started -= OnCancel;
            pauseActions.FindAction("Navigation").started -= OnNavigation;
            pauseActions.FindAction("Menu").started -= OnMenu;
            pauseActions.FindAction("Submit").started -= OnSubmit;
        }
        #endregion
        void OnSubmit(InputAction.CallbackContext context)
        {
            if (Time.timeScale == 1 && messageHandler.infoAvailable)
                OpenMoreInfo();
        }
        private void OpenMoreInfo()
        {
            pauseType = PauseType.Menu;
            Time.timeScale = 0;
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            GameplayMusic.current.HalfVolume();
            currentMenu = CurrentMenu.Notes;
            notesPress?.Invoke();
        }
        #region Main pause
        void OnPause(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (Time.timeScale == 0 && MenuHandler.current.NavigationMenu == NavigationMenu.Pause)
                    Resume();
                else if (MenuHandler.current.NavigationMenu == NavigationMenu.None && currentMenu == CurrentMenu.None)
                    SetPause();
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
        private void SetPause()
        {
            Time.timeScale = 0;
            pauseType = PauseType.Main;
            MenuHandler.current.NavigationMenu = NavigationMenu.Pause;
            onPause.Invoke(true);
            GameplayMusic.current.HalfVolume();
            GlobalSounds.current.Mute();
            HandCannonInput.instance.Disable();
        }

        public void BackToMainMenu()
        {
            Time.timeScale = 1;
            MenuHandler.current.NavigationMenu = NavigationMenu.None;
            pauseType = PauseType.None;
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            Disable();
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                GameplayMusic.current.Stop();
                gameScene.BackToMainMenu();
            });
        }
        /// <summary>
        /// Also called in button onclick
        /// </summary>
        public void Resume()
        {
            Time.timeScale = 1;
            MenuHandler.current.NavigationMenu = NavigationMenu.None;
            pauseType = PauseType.None;
            AudioListener.pause = false;
            onPause.Invoke(false);
            PlayerControllerInput.instance.InvokeUnscaledActions();
            GameplayMusic.current.RestoreVolume();
            GlobalSounds.current.Unmute();
            HandCannonInput.instance.Enable();
            pauseType = PauseType.None;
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
            }
        }
        public void OnNavigation(InputAction.CallbackContext context)
        {
            if (currentMenu != CurrentMenu.Selection)
                return;
            if (!context.started)
                return;

            Vector2 dir = context.ReadValue<Vector2>();
            if (dir.x > 0)
                EnableMinimap();
            else if (dir.x < 0)
                EnableInventory();
            if (dir.y > 0)
                EnableNotes();
            else if (dir.y < 0)
                EnableMission();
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
            onPlayerMenuPause?.Invoke(true);
            Time.timeScale = 0;
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            GameplayMusic.current.HalfVolume();
        }
        private void ResumeFromMenu()
        {
            onPlayerMenuPause.Invoke(false);
            Time.timeScale = 1;
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
            GameplayMusic.current.RestoreVolume();
            currentMenu = CurrentMenu.None;
            pauseType = PauseType.None;
        }
        public void FirstSelectItemNote()
        {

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