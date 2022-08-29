using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using MetroidDX.Data;
using MetroidDX.Game.Interactable;
using MetroidDX.Events;
using MetroidDX.Game.UI.Animations;

namespace MetroidDX.Game
{
    public class SceneHandler : MonoBehaviour
    {
        public static SceneHandler current;
        [SerializeField] AssetReference initialRoom;
        private Action OnLoadGame;
        private GameObject scenario;
        private void Awake()
        {
            if (current == null)
            {
                current = this;
                DontDestroyOnLoad(gameObject);
            }
            else Destroy(this);
        }
        public void SetCurrentScenario(GameObject cur)
        {
            scenario = cur;
        }
        public void DestroyScenario() => Destroy(scenario);
        public void BackToMainMenu()
        {
            SceneManager.LoadSceneAsync(0, LoadSceneMode.Single);
        }
        private void StartingLoad()
        {

        }
        public void LoadFromNewGame()
        {
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                AsyncOperation operation = SceneManager.LoadSceneAsync(1, LoadSceneMode.Single);
                StartCoroutine(WaitForSceneNewGame(operation));
            });
        }
        public void LoadFromRetryScreen()
        {
            StartingLoad();
        }
        public void LoadFromSaveGame()
        {
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                SaveStation.loaded = true;
                AsyncOperation operation = SceneManager.LoadSceneAsync(1, LoadSceneMode.Single);
                StartCoroutine(WaitForSceneLoadedGame(operation));
            });
        }
        IEnumerator WaitForSceneLoadedGame(AsyncOperation operation)
        {
            while (!operation.isDone)
            {
                yield return null;
            }
            DataHandler.LoadAll();
            Addressables.InstantiateAsync(
                $"Assets/Prefabs/Scenarios/{DataHandler.sectorName}.prefab"
            )
            .Completed += OnLoadCompleteSaveGame;
        }
        IEnumerator WaitForSceneNewGame(AsyncOperation operation)
        {
            while (!operation.isDone)
            {
                yield return null;
            }
            initialRoom.InstantiateAsync(Vector3.zero, Quaternion.identity, null).Completed += OnNewGameCompleteLoad;
        }
        void OnLoadCompleteSaveGame(AsyncOperationHandle<GameObject> obj)
        {
            Time.timeScale = 1f;
            DataHandler.isRestarting = false;
            GameEvents.instance.GameStart();
            SetCurrentScenario(obj.Result);
        }
        void OnNewGameCompleteLoad(AsyncOperationHandle<GameObject> obj)
        {
            SetCurrentScenario(obj.Result);
            DataHandler.LoadPlayerDefaultData();
            Time.timeScale = 1f;
            GameEvents.instance.GameStart();
            DataHandler.isRestarting = false;
        }
    }
}
