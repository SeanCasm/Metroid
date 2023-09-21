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
        private string roomPath = "Assets/Prefabs/Scenarios/T1 rooms/s_0.prefab";
        public readonly static Vector2 spawn = new(19.05f, 6.685999f);
        [SerializeField] UnityEvent onSceneEnabled;
        private new void Awake()
        {
            base.Awake();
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
            AsyncOperation operation = SceneManager.LoadSceneAsync(2, LoadSceneMode.Single);
        }
        private void LoadRoom(string roomPrefabPath)
        {
            this.roomPath = roomPrefabPath;
            StartCoroutine(nameof(LoadDataBeforeRoomLoads));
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
            yield return new WaitForSecondsRealtime(.5f);
            FadeAnimationCanvas.instance.StartFadeOut(() =>
            {
                CurrentZone c = RuntimeData.instance.LoadScenarioToRuntimeData(obj);
                GameEvents.instance.RoomChange(c);
            });
            yield return new WaitForSeconds(.5f);
            onSceneEnabled?.Invoke();
            inputModule.enabled = true;
            base.EnablePlayer();
            Time.timeScale = 1f;
        }
    }
}