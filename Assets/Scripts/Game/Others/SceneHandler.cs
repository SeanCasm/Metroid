using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Data;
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
        public void DestroyScenario() => Destroy(RuntimeData.instance.scenario.scenarioRef);
        protected void EnablePlayer()
        {
            GameEvents.instance.GameStart();
            GameEssentials.current.playerController.gameObject.SetActive(true);
            Time.timeScale = 1f;
        }
    }
}
