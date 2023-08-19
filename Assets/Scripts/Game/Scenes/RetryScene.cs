using System.Collections;
using System.Collections.Generic;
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
        public void LoadFromRetryScreen()
        {
            inputModule.enabled = false;
            if (Data.RuntimeData.instance.gameData != null)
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
                MetroidDX.Game.Interactable.SaveStation.loaded = true;
                AsyncOperation operation = SceneManager.LoadSceneAsync(1, LoadSceneMode.Single);
                StartCoroutine(WaitForSceneLoadedGame(operation));
            });
        }
        protected void OnNewGameCompleteLoad(AsyncOperationHandle<GameObject> obj)
        {
            StartGame(obj);
            GameEvents.instance.RoomChange("s_0");
        }
        private IEnumerator WaitForSceneNewGame(AsyncOperation operation)
        {
            while (!operation.isDone)
                yield return null;

            Addressables.InstantiateAsync(
               $"Assets/Prefabs/Scenarios/s_0.prefab"
           ).Completed += OnNewGameCompleteLoad;
        }
        IEnumerator WaitForSceneLoadedGame(AsyncOperation operation)
        {
            while (!operation.isDone)
            {
                yield return null;
            }
            inputModule.enabled = true;

            Addressables.InstantiateAsync(
                $"Assets/Prefabs/Scenarios/{RuntimeData.instance.scenario.zoneName}.prefab"
            )
            .Completed += OnLoadCompleteSaveGame;
        }

        private void OnLoadCompleteSaveGame(AsyncOperationHandle<GameObject> obj)
        {
            string scnName = obj.Result.name.Split("(")[0];
            StartGame(obj);
            GameEvents.instance.RoomChange(scnName);
        }
        private void StartGame(AsyncOperationHandle<GameObject> obj)
        {
            string scnName = obj.Result.name.Split("(")[0];
            RuntimeData.instance.scenario = new CurrentZone(obj.Result, scnName);
            base.EnablePlayer();
            inputModule.enabled = true;
            if (RuntimeData.newGame)
                RuntimeData.instance.LoadInitialKit();
            else
                RuntimeData.instance.LoadAll();
        }
    }
}
