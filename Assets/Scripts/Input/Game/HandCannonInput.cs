using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Metroid;

namespace MetroidDX.GameInput
{
    public class HandCannonInput : MonoBehaviour
    {
        public static HandCannonInput instance;
        private void Awake()
        {
            instance = this;
        }
        public void EnableAndSetCallbacks(IGunActions callbacks)
        {
            BaseGameInput.inputClass.Gun.SetCallbacks(callbacks);
            BaseGameInput.inputClass.Gun.Enable();
        }
        public void Disable()
        {
            BaseGameInput.inputClass.Gun.Disable();
        }
        public void Enable()
        {
            BaseGameInput.inputClass.Gun.Enable();
        }
    }
}
