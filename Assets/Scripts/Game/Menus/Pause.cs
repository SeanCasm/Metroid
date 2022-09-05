using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static Metroid;
using MetroidDX.GameInput;
using MetroidDX.Game.UI.Animations;

namespace MetroidDX.Game.UI
{
    public class Pause : MonoBehaviour, IPauseActions
    {
        #region Properties
        [SerializeField] UnityEvent<bool> onPause;
        public static System.Action<bool> OnPause;
        #endregion
        #region Unity Methods
        private void OnEnable()
        {
            PauseInput.instance.EnableAndSetCallbacks(this);
        }
        #endregion
        #region Private Methods
        #region UnityEvent
        /// <summary>
        /// Used in Resume button onclick event at playerMenu.

        #endregion
        void IPauseActions.OnPause(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (Time.timeScale == 0)
                {
                    Resume();
                }
                else
                {
                    onPause.Invoke(true);
                    Time.timeScale = 0;
                    PlayerControllerInput.instance.Disable();
                    HandCannonInput.instance.Disable();
                    GameMenuInput.instance.Disable();
                }
            }
        }
        public void BackToMainMenu()
        {
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            GameMenuInput.instance.Disable();
            PauseInput.instance.Disable();
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                SceneHandler.current.BackToMainMenu();
            });
        }
        /// <summary>
        /// Also called in button onclick
        /// </summary>
        public void Resume()
        {
            Time.timeScale = 1;
            onPause.Invoke(false);
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
            GameMenuInput.instance.Enable();
        }
        public void Options()
        {
            SettingsMenu.instance.gameObject.GetChild(0).SetActive(true);
            PauseInput.instance.Disable();
        }
        public void QuitGame()
        {
            Application.Quit();
        }
        public void OnPoint(InputAction.CallbackContext context)
        {
        }

        public void OnCancel(InputAction.CallbackContext context)
        {
        }

        public void OnSubmit(InputAction.CallbackContext context)
        {
        }

        public void OnRightClick(InputAction.CallbackContext context)
        {
        }

        public void OnClick(InputAction.CallbackContext context)
        {
        }


        #endregion
    }
}