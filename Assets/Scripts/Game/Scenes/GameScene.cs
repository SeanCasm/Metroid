using System.Collections;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Game.UI.Animations;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

namespace MetroidDX.Game.Scenes
{
    public class GameScene : SceneHandler
    {
        private string roomPath = "Assets/Prefabs/Scenarios/T5 rooms/mountain_1.prefab";
        public readonly static Vector2 spawn = new(-16.24f, 11.84f);
        [SerializeField] UnityEvent onSceneEnabled;
        private new void Awake()
        {
            base.Awake();
            inputModule.enabled = false;
            if (RuntimeData.newGame)
                LoadRoom(roomPath);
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
            AsyncOperation operation = SceneManager.LoadSceneAsync(4, LoadSceneMode.Single);
        }
        private void LoadRoom(string roomPrefabPath)
        {
            this.roomPath = roomPrefabPath;
            StartCoroutine(nameof(LoadDataBeforeRoomLoads));
        }
        public void LoadFinalCinematic()
        {
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                AsyncOperation operation = SceneManager.LoadSceneAsync(5, LoadSceneMode.Single);
            });
        }
        private IEnumerator LoadDataBeforeRoomLoads()
        {
            yield return new WaitUntil(() => GameEssentials.current != null);
            RuntimeData.instance.LoadData();

            Addressables.InstantiateAsync(roomPath).Completed += OnNewGame;

            void OnNewGame(AsyncOperationHandle<GameObject> obj)
            {
                StartCoroutine(nameof(GameDelay), obj);
            }
        }
        private IEnumerator GameDelay(AsyncOperationHandle<GameObject> obj)
        {
            yield return new WaitForSecondsRealtime(1f);
            CurrentZone c = RuntimeData.instance.LoadScenarioToRuntimeData(obj);
            GameEvents.instance.RoomChange(c);
            yield return new WaitUntil(() => FadeAnimationCanvas.instance.IsFadeOutCompleted);
            onSceneEnabled?.Invoke();
            base.EnablePlayer();
            Time.timeScale = 1f;
            inputModule.enabled = true;
        }
    }
}