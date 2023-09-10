using UnityEngine;
using MetroidDX.Events;
using UnityEngine.InputSystem.UI;
using UnityEngine.EventSystems;

namespace MetroidDX.Game
{
    public class SceneHandler : MonoBehaviour
    {
        protected InputSystemUIInputModule inputModule;
        protected void Awake()
        {
            inputModule = EventSystem.current.GetComponent<InputSystemUIInputModule>();
            inputModule.enabled = true;
        }
        protected void EnablePlayer()
        {
            GameEvents.instance.GameStart();
            GameEssentials.current.playerController.EnableAfterMainScene();
        }
    }
}
