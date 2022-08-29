using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Metroid;

namespace MetroidDX.GameInput
{
    public class GameMenuInput : MonoBehaviour
    {
        public static GameMenuInput instance;
        private void Awake()
        {
            instance = this;
        }
        public void EnableAndSetCallbacks(IGameMenuActions callbacks)
        {
            BaseGameInput.inputClass.GameMenu.SetCallbacks(callbacks);
            BaseGameInput.inputClass.GameMenu.Enable();
        }
        public void Disable()
        {
            BaseGameInput.inputClass.GameMenu.Disable();
        }
        public void Enable()
        {
            BaseGameInput.inputClass.GameMenu.Enable();
        }
    }
}
