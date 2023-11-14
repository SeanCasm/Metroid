using System.Collections;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Game.UI.Animations;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

namespace MetroidDX.Game.Scenes
{
    public class RetryScene : SceneHandler
    {
        private const string initialRoomPath = "Assets/Prefabs/Scenarios/mountain_1.prefab";
        private void OnEnable()
        {
            Time.timeScale = 1;
        }
        public void LoadFromRetryScreen()
        {
            inputModule.enabled = false;
            if (RuntimeData.instance.GameData != null)
                LoadFromSaveGame();
            else
                LoadFromNewGame();
        }
        public void LoadFromNewGame()
        {
            inputModule.enabled = false;
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                AsyncOperation operation = SceneManager.LoadSceneAsync(1, LoadSceneMode.Single);
                StartCoroutine(nameof(WaitForSceneNewGame), operation);
            });
        }

        public void LoadFromSaveGame()
        {
            inputModule.enabled = false;
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                AsyncOperation operation = SceneManager.LoadSceneAsync(3, LoadSceneMode.Single);
                StartCoroutine(WaitForSceneLoadedGame(operation));
            });
        }
        private IEnumerator WaitForSceneNewGame(AsyncOperation operation)
        {
            while (!operation.isDone)
                yield return null;

            Addressables.InstantiateAsync(initialRoomPath)
            .Completed += OnLoadCompleted;
        }
        IEnumerator WaitForSceneLoadedGame(AsyncOperation operation)
        {
            while (!operation.isDone)
            {
                yield return null;
            }
            inputModule.enabled = true;

            Addressables.InstantiateAsync(
                $"Assets/Prefabs/Scenarios/{RuntimeData.instance.Scenario.zoneName}.prefab"
            )
            .Completed += OnLoadCompleted;
        }

        private void OnLoadCompleted(AsyncOperationHandle<GameObject> obj)
        {
            StartCoroutine(base.GameDelay(obj));
        }
    }
}
