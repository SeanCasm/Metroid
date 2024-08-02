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
        bool fireIsLocked;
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
            Enable();
        }
        public void SetFire(bool enable)
        {
            if (enable)
                am.FindAction("Fire").Enable();
            else
                am.FindAction("Fire").Disable();

            fireIsLocked = !enable;
        }
        public void Disable()
        {
            am.Disable();
        }
        public void Enable()
        {
            am.Enable();
            if (fireIsLocked)
                am.FindAction("Fire").Disable();
        }
    }
}
