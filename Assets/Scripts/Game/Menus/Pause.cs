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

namespace MetroidDX.Game.UI
{
    public class Pause : MonoBehaviour, IPauseActions
    {
        #region Properties
        [SerializeField] UnityEvent<bool> onPause;
        [SerializeField] UnityEvent backToMain;
        public static System.Action<bool> onGamePause;
        #endregion
        #region Unity Methods
        private void OnEnable()
        {
            PauseInput.instance.EnableAndSetCallbacks(this);
        }
        #endregion
        void IPauseActions.OnPause(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (Time.timeScale == 0 && DataHandler.navigationMenu == NavigationMenu.Pause)
                    Resume();
                else if (DataHandler.navigationMenu == NavigationMenu.None)
                    SetPause();
            }
        }
        private void SetPause()
        {
            Time.timeScale = 0;
            DataHandler.navigationMenu = NavigationMenu.Pause;
            onPause.Invoke(true);
            AudioListener.pause = true;
            GlobalMusic.current.HalfVolume();
            HandCannonInput.instance.Disable();
            GameMenuInput.instance.Disable();
        }
        public void BackToMainMenu()
        {
            Time.timeScale = 1;
            DataHandler.navigationMenu = NavigationMenu.None;
            AudioListener.pause = false;
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            GameMenuInput.instance.Disable();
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
            AudioListener.pause = false;
            onPause.Invoke(false);
            PlayerControllerInput.instance.InvokeUnscaledActions();
            GlobalMusic.current.RestoreVolume();
            HandCannonInput.instance.Enable();
            GameMenuInput.instance.Enable();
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
        public void OnCancel(InputAction.CallbackContext context)
        {
            if (context.started)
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
        }
    }
}