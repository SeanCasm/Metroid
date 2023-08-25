using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Game.UI.Animations;
using Unity.Services.Analytics.Platform;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

namespace MetroidDX.Game.Scenes
{
    public class GameScene : SceneHandler
    {
        private string roomName = "s_0";
        public readonly static Vector2 spawn = new(19.05f, 6.685999f);
        private new void Awake()
        {
            base.Awake();
            if (RuntimeData.newGame)
                LoadRoom(roomName);
            else
                LoadRoom(RuntimeData.instance.GameData.actualRoom);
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
        private void LoadRoom(string roomName)
        {
            this.roomName = roomName;
            StartCoroutine(nameof(LoadDataBeforeRoomLoads));
        }
        private IEnumerator LoadDataBeforeRoomLoads()
        {
            yield return new WaitUntil(() => GameEssentials.current != null);
            RuntimeData.instance.LoadData();

            Addressables.InstantiateAsync(
               $"Assets/Prefabs/Scenarios/{roomName}.prefab"
           ).Completed += OnNewGame;

            void OnNewGame(AsyncOperationHandle<GameObject> obj)
            {
                StartCoroutine(nameof(GameDelay), obj);
            }
        }
        private IEnumerator GameDelay(AsyncOperationHandle<GameObject> obj)
        {
            yield return new WaitForSecondsRealtime(.5f);
            FadeAnimationCanvas.instance.StartFadeOut(() =>
            {
                GameEvents.instance.RoomChange(roomName);
                RuntimeData.instance.Scenario = new CurrentZone(obj.Result, roomName);
            });
            yield return new WaitForSeconds(.5f);
            inputModule.enabled = true;
            base.EnablePlayer();
            Time.timeScale = 1f;
        }
    }
}