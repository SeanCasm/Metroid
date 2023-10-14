using System.Collections;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Game.Map;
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
            if (Data.RuntimeData.instance.GameData != null)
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
                AsyncOperation operation = SceneManager.LoadSceneAsync(1, LoadSceneMode.Single);
                StartCoroutine(WaitForSceneLoadedGame(operation));
            });
        }
        protected void OnNewGameCompleteLoad(AsyncOperationHandle<GameObject> obj)
        {
            StartGame(obj);
        }
        private IEnumerator WaitForSceneNewGame(AsyncOperation operation)
        {
            while (!operation.isDone)
                yield return null;

            Addressables.InstantiateAsync(initialRoomPath)
            .Completed += OnNewGameCompleteLoad;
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
            .Completed += OnLoadCompleteSaveGame;
        }

        private void OnLoadCompleteSaveGame(AsyncOperationHandle<GameObject> obj)
        {
            StartGame(obj);
        }
        private void StartGame(AsyncOperationHandle<GameObject> obj)
        {
            CurrentZone c = RuntimeData.instance.LoadScenarioToRuntimeData(obj);
            GameEvents.instance.RoomChange(c);
            base.EnablePlayer();
            inputModule.enabled = true;
            RuntimeData.instance.LoadData();
        }
    }
}
