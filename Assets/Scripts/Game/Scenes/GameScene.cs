using System.Collections;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Game.UI;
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
            {
                StartCoroutine(WaitFor());
            }
            else
            {
                this.roomPath = RuntimeData.instance.GameData.actualRoom;
                StartCoroutine(WaitFor());
            }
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
            StartCoroutine(nameof(WaitFor));
        }
        public void LoadFinalCinematic()
        {
            FadeAnimationCanvas.instance.StartFadeIn(() =>
            {
                AsyncOperation operation = SceneManager.LoadSceneAsync(5, LoadSceneMode.Single);
            });
        }
        private IEnumerator WaitFor()
        {
            yield return new WaitUntil(() => GameEssentials.current != null);
            Addressables.InstantiateAsync(roomPath).Completed += OnLoadCompleted;
        }
        private void OnLoadCompleted(AsyncOperationHandle<GameObject> obj)
        {
            StartCoroutine(base.GameDelay(obj));
            onSceneEnabled?.Invoke();
        }
    }
}