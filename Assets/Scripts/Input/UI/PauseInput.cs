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
        private PauseActions pauseActions = BaseGameInput.current.inputClass.Pause;
        private void Awake()
        {
            instance = this;
        }
        public void EnableAndSetCallbacks(IPauseActions callbacks)
        {
            pauseActions.SetCallbacks(callbacks);
            pauseActions.Enable();
            SetPauseMenu(false);
        }
        public void SetActivePause(bool active)
        {
            if (active)
                pauseActions.Pause.Enable();
            else
                pauseActions.Pause.Disable();
        }
        public void Disable()
        {
            pauseActions.Disable();
        }
        public void Enable(bool enableAD = false)
        {
            pauseActions.Enable();
            SetPauseMenu(enableAD);
        }
        public void SetPauseMenu(bool enabled)
        {
            if (enabled)
                pauseActions.AD.Enable();
            else
                pauseActions.AD.Disable();
        }
    }
}
