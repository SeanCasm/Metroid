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
using UnityEngine.InputSystem.UI;
using UnityEngine.EventSystems;
using MetroidDX.Player.Gun;
using MetroidDX.Player.Inventory;
using MetroidDX.Player.Health;

namespace MetroidDX.Game
{
    public class SceneHandler : MonoBehaviour
    {
        public static SceneHandler current;
        [SerializeField] AssetReference initialRoom;
        private Action OnLoadGame;
        public GameObject scenario { get; set; }
        private InputSystemUIInputModule inputModule;
        private void Awake()
        {
            inputModule = EventSystem.current.GetComponent<InputSystemUIInputModule>();
            if (current == null)
            {
                current = this;
                DontDestroyOnLoad(gameObject);
            }
            else Destroy(this);
        }
        public void DestroyScenario() => Destroy(scenario);
        public void BackToMainMenu()
        {
            inputModule.enabled = true;
            SceneManager.LoadSceneAsync(0, LoadSceneMode.Single);
        }
        public void LoadRetryScene()
        {
            inputModule.enabled = true;
            AsyncOperation operation = SceneManager.LoadSceneAsync(2, LoadSceneMode.Single);
            StartCoroutine(WaitForRetryScene(operation));
        }
        public void LoadFromNewGame()
        {
            inputModule.enabled = false;
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                AsyncOperation operation = SceneManager.LoadSceneAsync(1, LoadSceneMode.Single);
                StartCoroutine(WaitForSceneNewGame(operation));
            });
        }
        public void LoadFromRetryScreen()
        {
            inputModule.enabled = false;
            if (Data.RuntimeData.instance.gameData != null)
                LoadFromSaveGame();
            else
                LoadFromNewGame();
        }
        public void LoadFromSaveGame()
        {
            inputModule.enabled = false;
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                SaveStation.loaded = true;
                AsyncOperation operation = SceneManager.LoadSceneAsync(1, LoadSceneMode.Single);
                StartCoroutine(WaitForSceneLoadedGame(operation));
            });
        }
        IEnumerator WaitForRetryScene(AsyncOperation operation)
        {
            while (!operation.isDone)
            {
                yield return null;
            }
        }
        IEnumerator WaitForSceneLoadedGame(AsyncOperation operation)
        {
            while (!operation.isDone)
            {
                yield return null;
            }
            inputModule.enabled = true;
            RuntimeData.instance.LoadAll();
            Addressables.InstantiateAsync(
                $"Assets/Prefabs/Scenarios/{RuntimeData.instance.sectorName}.prefab"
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
        private void OnLoadCompleteSaveGame(AsyncOperationHandle<GameObject> obj)
        {
            string scnName = obj.Result.name.Split("(")[0];
            StartGame(obj);
            GameEvents.instance.RoomChange(scnName);
        }
        private void OnNewGameCompleteLoad(AsyncOperationHandle<GameObject> obj)
        {
            StartGame(obj);
            GameEvents.instance.RoomChange("s_0");
        }
        private void StartGame(AsyncOperationHandle<GameObject> obj)
        {
            Time.timeScale = 1f;
            GameEvents.instance.GameStart();
            scenario = obj.Result;
            inputModule.enabled = true;
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.GetComponentInParent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;

            RuntimeData.instance.LoadInitialKit();
        }
    }
}
