using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using MetroidDX.Game.UI.Animations;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MetroidDX.Game.Scenes
{
    public class ShipScene : SceneHandler
    {
        public void LoadGameScene()
        {
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                RuntimeData.newGame = true;
                AsyncOperation operation = SceneManager.LoadSceneAsync(1, LoadSceneMode.Additive);
                operation.completed += OnComplete;
            });
        }
        private new void OnComplete(AsyncOperation asyncOperation) => SceneManager.UnloadSceneAsync(3);
    }
}
