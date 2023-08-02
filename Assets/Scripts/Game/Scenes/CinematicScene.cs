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
                RuntimeData.newGame = true;
                AsyncOperation operation = SceneManager.LoadSceneAsync(1, LoadSceneMode.Additive);
                operation.completed += OnComplete;
            });
        }
        private void OnComplete(AsyncOperation asyncOperation) => SceneManager.UnloadSceneAsync(3);
    }
}
