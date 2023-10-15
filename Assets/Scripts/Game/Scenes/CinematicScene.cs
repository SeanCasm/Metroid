using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using MetroidDX.Game.UI.Animations;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace MetroidDX.Game.Scenes
{
    public class CinematicScene : SceneHandler
    {
        [SerializeField] PlayerInput playerInput;
        [SerializeField] GameObject eventSystem;

        public void LoadGameScene()
        {
            if (!playerInput.enabled)
                return;

            playerInput.enabled = false;
            Destroy(playerInput);
            Destroy(eventSystem);
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                AsyncOperation operation = SceneManager.LoadSceneAsync(3, LoadSceneMode.Additive);
                operation.completed += OnComplete;
            });
        }
        public void LoadCreditsAndStats()
        {
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                AsyncOperation operation = SceneManager.LoadSceneAsync(6, LoadSceneMode.Single);
            });
        }
        private void OnComplete(AsyncOperation asyncOperation)
        {
            SceneManager.UnloadSceneAsync(2);

        }
    }
}
