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
                AsyncOperation operation = SceneManager.LoadSceneAsync(4, LoadSceneMode.Additive);
                operation.completed += OnComplete;
            });
        }
        public new void LoadSceneDirectly(int index)
        {
            var music = GameObject.Find("[INTRO_MUSIC]");
            if (music != null)
                Destroy(music);
            base.LoadSceneDirectly(index);
        }
        public void LoadCreditsAndStats()
        {
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                AsyncOperation operation = SceneManager.LoadSceneAsync(7, LoadSceneMode.Single);
            });
        }
        private void OnComplete(AsyncOperation asyncOperation)
        {
            SceneManager.UnloadSceneAsync(3);

        }
    }
}
