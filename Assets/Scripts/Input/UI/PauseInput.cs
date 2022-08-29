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
            BaseGameInput.inputClass.Pause.SetCallbacks(callbacks);
            BaseGameInput.inputClass.Pause.Enable();
        }
        public void Disable()
        {
            BaseGameInput.inputClass.Pause.Disable();
        }
        public void Enable()
        {
            BaseGameInput.inputClass.Pause.Enable();
        }
    }
}
