using UnityEngine;
namespace MetroidDX.Player
{
    public class MorphShield : MonoBehaviour
    {
        [SerializeField] PlayerPowerState powerState;
        bool isLocked = false;
        bool available = false;
        public void UnlockItem(bool available)
        {
            this.available = available;
        }
        public void Switch()
        {
            if (!available)
                return;
            if (isLocked)
                Disable();
            else
                Enable();
        }
        public bool IsShieldActivated => powerState.currentPower == PowerState.MorphShield;
        void Enable()
        {
            powerState.EnableMorphShield();
            GetComponentInParent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
            gameObject.SetActive(true);
            isLocked = true;
            Invoke(nameof(Disable), 2);
        }
        void Disable()
        {
            powerState.DisableMorphShield();
            GetComponentInParent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            gameObject.SetActive(false);
            Invoke(nameof(Cooldown), 3);
        }
        void Cooldown()
        {
            isLocked = false;
        }
    }
}