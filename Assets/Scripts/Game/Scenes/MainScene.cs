using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.UI.Animations;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace MetroidDX.Game.Scenes
{
    public class MainScene : SceneHandler
    {
        public void LoadIntroNewGame()
        {
            inputModule.enabled = false;
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                AsyncOperation operation = SceneManager.LoadSceneAsync(3, LoadSceneMode.Single);
            });
        }
        public void LoadFromSaveGame()
        {
            inputModule.enabled = false;
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                AsyncOperation operation = SceneManager.LoadSceneAsync(1, LoadSceneMode.Single);
            });
        }
    }
}
