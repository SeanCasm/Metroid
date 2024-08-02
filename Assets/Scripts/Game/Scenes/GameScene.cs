using System.Collections;
using MetroidDX.Data;
using MetroidDX.Game.UI;
using MetroidDX.Game.UI.Animations;
using MetroidDX.Player;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace MetroidDX.Game.Scenes
{
    /// <summary>
    /// Attached in "Game" scene
    /// </summary>
    public class GameScene : SceneHandler
    {
        [SerializeField] UnityEvent onSceneEnabled;
        private new void Awake()
        {
            base.Awake();
            inputModule.enabled = false;
        }
        public void BackToMainMenu()
        {
            inputModule.enabled = false;
            SceneManager.LoadSceneAsync(0, LoadSceneMode.Single);
        }
        public void LoadRetryScene()
        {
            inputModule.enabled = false;
            AsyncOperation operation = SceneManager.LoadSceneAsync(5, LoadSceneMode.Single);
        }
        public void LoadFinalCinematic()
        {
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                AsyncOperation operation = SceneManager.LoadSceneAsync(6, LoadSceneMode.Single);
            });
        }
        public void OnRoomLoadCompleted()
        {
            var playerPosition = RuntimeData.instance.GetPosition();
            FadeAnimationCanvas.instance.StartFadeOut();
            StartCoroutine(GameDelay(playerPosition));
            onSceneEnabled?.Invoke();
        }
        IEnumerator GameDelay(Vector2 playerPosition)
        {
            var player = FindObjectOfType<PlayerController>();
            player.SetTransformPosition(playerPosition);

            yield return new WaitUntil(() => FadeAnimationCanvas.instance.IsFadeOutCompleted);
            player.EnableAfterMainScene();
            Time.timeScale = 1f;
            inputModule.enabled = true;
            Pause.current.Enable();
        }
    }
}