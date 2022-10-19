using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static Metroid;

namespace MetroidDX.GameInput
{
    public class PauseInput : MonoBehaviour
    {
        public static PauseInput instance;
        private void Awake()
        {
            instance = this;
        }
        public void EnableAndSetCallbacks(IPauseActions callbacks)
        {
            BaseGameInput.current.inputClass.Pause.SetCallbacks(callbacks);
            BaseGameInput.current.inputClass.Pause.Enable();
        }
        public void SetActivePause(bool active)
        {
            if (active)
                BaseGameInput.current.inputClass.Pause.Pause.Enable();
            else
                BaseGameInput.current.inputClass.Pause.Pause.Disable();
        }
        public void Disable()
        {
            BaseGameInput.current.inputClass.Pause.Disable();
        }
        public void Enable()
        {
            BaseGameInput.current.inputClass.Pause.Enable();
        }
    }
}
