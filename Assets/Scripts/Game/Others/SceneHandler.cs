using UnityEngine;
using MetroidDX.Events;
using UnityEngine.InputSystem.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using MetroidDX.Game.UI.Animations;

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
            GameEvents.instance.GameStart();
            GameEssentials.current.playerController.EnableAfterMainScene();
        }
        public void LoadSceneDirectly(int index)
        {
            FadeAnimationCanvas.instance.StartFadeIn(() =>
           {
               SceneManager.LoadSceneAsync(index, LoadSceneMode.Single);
           });

        }
    }
}
