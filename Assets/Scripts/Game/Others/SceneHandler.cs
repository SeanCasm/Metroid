using UnityEngine;
using MetroidDX.Events;
using UnityEngine.InputSystem.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using MetroidDX.Game.UI.Animations;
using System.Collections;
using UnityEngine.ResourceManagement.AsyncOperations;
using MetroidDX.Data;
using MetroidDX.Game.UI;

namespace MetroidDX.Game
{
    public class SceneHandler : MonoBehaviour
    {
        protected InputSystemUIInputModule inputModule;
        protected void Awake()
        {
            EventSystem.current.TryGetComponent(out inputModule);
            if (inputModule)
                inputModule.enabled = true;
        }
        protected void EnablePlayer()
        {
            GameEssentials.current.playerController.EnableAfterMainScene();
        }
        public void LoadSceneDirectly(int index)
        {
            FadeAnimationCanvas.instance.StartFadeIn(() =>
           {
               SceneManager.LoadSceneAsync(index, LoadSceneMode.Single);
           });

        }
        protected IEnumerator GameDelay(AsyncOperationHandle<GameObject> obj)
        {
            RuntimeData.instance.LoadData();
            FadeAnimationCanvas.instance.StartFadeOut();
            CurrentZone c = RuntimeData.instance.LoadScenarioToRuntimeData(obj.Result);
            GameEvents.instance.RoomChange(c);
            yield return new WaitUntil(() => FadeAnimationCanvas.instance.IsFadeOutCompleted);
            EnablePlayer();
            Time.timeScale = 1f;
            inputModule.enabled = true;
            Pause.current.Enable();
        }
    }
}
