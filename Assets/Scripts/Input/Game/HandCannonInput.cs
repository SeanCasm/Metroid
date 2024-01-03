using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MetroidDX.GameInput
{
    public class HandCannonInput : MonoBehaviour
    {
        public static HandCannonInput instance;
        InputActionMap am;
        HandCannon handCannon;
        private void OnEnable()
        {
            instance = this;
            am = BaseGameInput.current.GetActionMap("HandCannon");
        }
        private void OnDisable()
        {
            am.FindAction("Tab").started -= handCannon.OnTabStart;
            am.FindAction("Tab").performed -= handCannon.OnTabPerform;
            am.FindAction("Fire").started -= handCannon.OnFireStart;
            am.FindAction("Fire").performed -= handCannon.OnFirePerform;
            am.FindAction("Fire").canceled -= handCannon.OnFireCancel;
        }
        public void EnableAndSetCallbacks(HandCannon handCannon)
        {
            this.handCannon = handCannon;

            am.FindAction("Tab").started += handCannon.OnTabStart;
            am.FindAction("Tab").performed += handCannon.OnTabPerform;
            am.FindAction("Fire").started += handCannon.OnFireStart;
            am.FindAction("Fire").performed += handCannon.OnFirePerform;
            am.FindAction("Fire").canceled += handCannon.OnFireCancel;
            am.Enable();
        }
        public void SetFire(bool enable)
        {
            if (enable)
                am.FindAction("Fire").Enable();
            else
            {
                handCannon.CancelOnShinespark();
                am.FindAction("Fire").Disable();
            }
        }
        public void Disable()
        {
            am.Disable();
        }
        public void Enable()
        {
            am.Enable();
        }
    }
}
