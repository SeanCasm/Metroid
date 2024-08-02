using MetroidDX.Data;
using MetroidDX.Game.UI.Animations;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MetroidDX.Game.Scenes
{
    public class RetryScene : SceneHandler
    {
        private void OnEnable()
        {
            Time.timeScale = 1;
        }
        public void LoadFromRetryScreen()
        {
            inputModule.enabled = false;
            if (RuntimeData.newGame)
                LoadFromNewGame();
            else
                LoadFromSaveGame();
        }
        public void LoadFromNewGame()
        {
            inputModule.enabled = false;
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                AsyncOperation operation = SceneManager.LoadSceneAsync(1, LoadSceneMode.Single);
            });
        }

        public void LoadFromSaveGame()
        {
            inputModule.enabled = false;
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                AsyncOperation operation = SceneManager.LoadSceneAsync(4, LoadSceneMode.Single);
            });
        }

    }
}
