using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using MetroidDX.Events;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

namespace MetroidDX.Game.Scenes
{
    public class GameScene : SceneHandler
    {
        private const string initialRoom = "s_0";
        private new void Awake()
        {
            base.Awake();
            if (RuntimeData.newGame)
                LoadInitialRoom();
        }
        public void BackToMainMenu()
        {
            inputModule.enabled = false;
            SceneManager.LoadSceneAsync(0, LoadSceneMode.Single);
        }
        public void LoadRetryScene()
        {
            inputModule.enabled = false;
            AsyncOperation operation = SceneManager.LoadSceneAsync(2, LoadSceneMode.Single);
        }
        private void LoadInitialRoom()
        {

            Addressables.InstantiateAsync(
               $"Assets/Prefabs/Scenarios/{initialRoom}.prefab"
           ).Completed += OnNewGame;
            void OnNewGame(AsyncOperationHandle<GameObject> obj)
            {
                StartCoroutine(nameof(GameDelay), obj.Result);
            }

        }
        private IEnumerator GameDelay(GameObject obj)
        {
            yield return new WaitUntil(() => GameEssentials.current != null);
            RuntimeData.instance.LoadInitialKit();
            base.EnablePlayer();
            GameEvents.instance.RoomChange(initialRoom);
            RuntimeData.instance.scenario = new CurrentZone(obj, initialRoom);
            yield return new WaitForSeconds(.5f);
            inputModule.enabled = true;
            Time.timeScale = 1f;
        }
    }
}