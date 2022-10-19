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
            BaseGameInput.current.inputClass.GameMenu.SetCallbacks(callbacks);
            BaseGameInput.current.inputClass.GameMenu.Enable();
        }
        public void SetActiveHorizontal(bool enable)
        {
            if (enable)
                BaseGameInput.current.inputClass.GameMenu.AD.Enable();
            else
                BaseGameInput.current.inputClass.GameMenu.AD.Disable();
        }
        public void Disable()
        {
            BaseGameInput.current.inputClass.GameMenu.Disable();
        }
        public void Enable()
        {
            BaseGameInput.current.inputClass.GameMenu.Enable();
        }
    }
}
