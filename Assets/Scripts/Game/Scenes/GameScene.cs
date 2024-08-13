using System.Collections;
using MetroidDX.Data;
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
        [SerializeField] PlayerController player;
        [SerializeField] UnityEvent onSceneEnabled;
        [SerializeField] UnityEvent<bool> onSceneEnabledFromSavegame;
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
        }
        IEnumerator GameDelay(Vector2 playerPosition)
        {
            if (RuntimeData.newGame)
            {
                player.EnableAfterMainScene(true, 2);
            }
            else
            {
                player.EnableAfterMainScene(false, 6);
                onSceneEnabledFromSavegame?.Invoke(true);
            }
            player.SetPosition(playerPosition);
            Time.timeScale = 1;
            yield return new WaitUntil(() => player.GroundState == GroundState.Stand);
            if (!RuntimeData.newGame)
                onSceneEnabledFromSavegame?.Invoke(false);
            player.StopSaveAnimation();
            onSceneEnabled?.Invoke();
            inputModule.enabled = true;
        }
    }
}