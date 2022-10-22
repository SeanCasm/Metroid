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
            BaseGameInput.current.inputClass.Gun.SetCallbacks(callbacks);
            BaseGameInput.current.inputClass.Gun.Enable();
        }
        public void SetFire(bool enable)
        {
            if (enable)
                BaseGameInput.current.inputClass.Gun.Fire.Enable();
            else
                BaseGameInput.current.inputClass.Gun.Fire.Disable();
        }
        public void Disable()
        {
            BaseGameInput.current.inputClass.Gun.Disable();
        }
        public void Enable()
        {
            BaseGameInput.current.inputClass.Gun.Enable();
        }
    }
}
