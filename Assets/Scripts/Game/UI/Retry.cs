using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using MetroidDX.Game.UI.Animations;
using UnityEngine.EventSystems;

namespace MetroidDX.Game.UI
{
    /// <summary>
    /// This class handle with the retry menu when player is dead.
    /// </summary>
    public class Retry : MonoBehaviour
    {
        [SerializeField] MetroidDX.Game.Scenes.RetryScene retryScene;
        private void OnEnable()
        {
            EventSystem.current.firstSelectedGameObject = gameObject.GetChild(0);
        }
        public void Back2MainMenu()
        {
            FadeAnimationCanvas.instance.StartFadeIn(Callback);

            void Callback()
            {
                Time.timeScale = 1;
                AudioListener.pause = false;
                SceneManager.LoadSceneAsync(0, LoadSceneMode.Single);
            }
        }
        public void ReloadScene()
        {
            // FadeAnimationCanvas.instance.StartFadeIn(
            //     () =>
            //         {
            //             SceneHandler.current.LoadFromRetryScreen();
            //         }
            // );
            retryScene.LoadFromRetryScreen();
        }
        public void Quit()
        {
            Application.Quit();
        }
    }
}