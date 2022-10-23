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
        public void EnableAndSetCallbacks(IHandCannonActions callbacks)
        {
            BaseGameInput.current.inputClass.HandCannon.SetCallbacks(callbacks);
            BaseGameInput.current.inputClass.HandCannon.Enable();
        }
        public void SetFire(bool enable)
        {
            if (enable)
                BaseGameInput.current.inputClass.HandCannon.Fire.Enable();
            else
                BaseGameInput.current.inputClass.HandCannon.Fire.Disable();
        }
        public void Disable()
        {
            BaseGameInput.current.inputClass.HandCannon.Disable();
        }
        public void Enable()
        {
            BaseGameInput.current.inputClass.HandCannon.Enable();
        }
    }
}
