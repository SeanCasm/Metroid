using UnityEngine;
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
        public void LoadSceneDirectly(int index)
        {
            FadeAnimationCanvas.instance.StartFadeIn(() =>
           {
               SceneManager.LoadSceneAsync(index, LoadSceneMode.Single);
           });
        }

    }
}
