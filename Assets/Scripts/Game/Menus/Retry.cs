using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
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
        private void OnEnable()
        {
            EventSystem.current.firstSelectedGameObject = gameObject.GetChild(0);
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
        public void Quit()
        {
            Application.Quit();
        }
    }
}