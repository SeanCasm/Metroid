using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using MetroidDX.Game.UI.Animations;
using MetroidDX.Events;

namespace MetroidDX.Game.UI
{
    /// <summary>
    /// This class represents the retry screen when player is dead.
    /// </summary>
    public class Retry : MonoBehaviour
    {
        #region Properties
        [SerializeField] GameObject retryCanvas;
        #endregion
        #region Unity Methods
        private void OnEnable()
        {
            PlayerEvents.current.onPlayerDeathFinish += EnableRetry;
        }
        private void OnDisable()
        {
            PlayerEvents.current.onPlayerDeathFinish -= EnableRetry;
        }
        #endregion
        #region Private Methods
        private void EnableRetry()
        {
            retryCanvas.SetActive(true);
        }
        public void Back2MainMenu()
        {
            FadeAnimationCanvas.instance.StartFadeOut(
                () =>
                    {
                        SceneManager.LoadSceneAsync(0, LoadSceneMode.Single);
                    }
            );
        }
        public void ReloadScene()
        {
            FadeAnimationCanvas.instance.StartFadeIn(
                () =>
                    {
                        SceneManager.LoadSceneAsync(1, LoadSceneMode.Single);
                    }
            );
        }
        #endregion
    }
}