using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using MetroidDX.GameInput;
using MetroidDX.Game.UI.Animations;
using MetroidDX.Audio;
using MetroidDX.Data;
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
        [SerializeField] UnityEvent backFromMenu, backFromItemMenu, backFromNotes;
        [SerializeField] ButtonUtilities buttonEssentials;
        [SerializeField] MessageHandler messageHandler;
        [SerializeField] MetroidDX.Game.Scenes.GameScene gameScene;
        public CurrentMenu currentMenu { get; set; } = CurrentMenu.None;
        public PauseType pauseType { get; set; } = PauseType.None;
        public static System.Action<bool> onGamePause;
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
            if (context.started && currentMenu == CurrentMenu.None && messageHandler.infoAvailable)
                OpenMoreInfo();
        }
        private void OpenMoreInfo()
        {
            pauseType = PauseType.Menu;
            Time.timeScale = 0;
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            GlobalMusic.current.HalfVolume();
            currentMenu = CurrentMenu.Notes;
            notesPress?.Invoke();
        }
        #region Main pause
        void OnPause(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (Time.timeScale == 0 && RuntimeData.instance.navigationMenu == NavigationMenu.Pause)
                    Resume();
                else if (RuntimeData.instance.navigationMenu == NavigationMenu.None && currentMenu == CurrentMenu.None)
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
            Data.RuntimeData.instance.navigationMenu = NavigationMenu.Pause;
            onPause.Invoke(true);
            AudioListener.pause = true;
            GlobalMusic.current.HalfVolume();
            HandCannonInput.instance.Disable();
        }

        public void BackToMainMenu()
        {
            Time.timeScale = 1;
            Data.RuntimeData.instance.navigationMenu = NavigationMenu.None;
            pauseType = PauseType.None;
            AudioListener.pause = false;
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            Disable();
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                GlobalMusic.current.Stop();
                gameScene.BackToMainMenu();
            });
        }
        /// <summary>
        /// Also called in button onclick
        /// </summary>
        public void Resume()
        {
            Time.timeScale = 1;
            Data.RuntimeData.instance.navigationMenu = NavigationMenu.None;
            pauseType = PauseType.None;
            AudioListener.pause = false;
            onPause.Invoke(false);
            PlayerControllerInput.instance.InvokeUnscaledActions();
            GlobalMusic.current.RestoreVolume();
            HandCannonInput.instance.Enable();
            pauseType = PauseType.None;
        }
        public void Options()
        {
            SettingsMenu.instance.Enable();
            SetActivePause(false);
        }
        public void QuitGame()
        {
            Application.Quit();
        }

        private void MainPauseNavigation()
        {
            switch (Data.RuntimeData.instance.navigationMenu)
            {
                case NavigationMenu.Pause:
                    Resume();
                    break;
                case NavigationMenu.Options:
                    backToMain.Invoke();
                    SettingsMenu.instance.DisableOptions();
                    Data.RuntimeData.instance.navigationMenu = NavigationMenu.Pause;
                    SetActivePause(true);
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
                case CurrentMenu.Mission:
                    // backFromItemMenu?.Invoke();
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
            GlobalMusic.current.HalfVolume();
        }
        private void ResumeFromMenu()
        {
            onPlayerMenuPause.Invoke(false);
            Time.timeScale = 1;
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
            GlobalMusic.current.RestoreVolume();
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
            currentMenu = CurrentMenu.Mission;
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
        Selection, Item, Map, Mission, Notes, None
    }
}