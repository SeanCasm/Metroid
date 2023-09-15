using UnityEngine;

namespace MetroidDX.Game.UI
{
    public class DeviceBinding : MonoBehaviour
    {
        [SerializeField] RebindKey[] keyboardRebinds, gamepadRebinds;
        public void ResetKeyboardBindings()
        {
            foreach (RebindKey item in keyboardRebinds)
                item.RemoveRebindsAndUpdateDisplay();
        }
        public void ResetGamepadBindings()
        {
            foreach (RebindKey item in gamepadRebinds)
                item.RemoveRebindsAndUpdateDisplay();
        }
    }
}