using UnityEngine;
using UnityEngine.UI;

namespace MetroidDX.Game.UI
{
    public class DefaultSettings : MonoBehaviour
    {
        [SerializeField]
        Button resetButton;
        [SerializeField]
        RebindKey[] keyboardRebinds, gamepadRebinds;
        System.Action ResetBindingAction;
        #region UI
        public void ResetActiveBindings()
        {
            ResetBindingAction?.Invoke();
        }
        public void SetResetActiveBindings(bool isKeyboard)
        {
            if (isKeyboard)
                ResetBindingAction = ResetKeyboardBindings;
            else
                ResetBindingAction = ResetGamepadBindings;
        }
        public void SetSelectOnUp(Selectable selectable)
        {
            Navigation buttonNav = resetButton.navigation;
            buttonNav.selectOnUp = selectable;
            resetButton.navigation = buttonNav;
        }
        #endregion

        private void ResetKeyboardBindings()
        {
            foreach (RebindKey item in keyboardRebinds)
                item.RemoveRebindsAndUpdateDisplay();
        }
        private void ResetGamepadBindings()
        {
            foreach (RebindKey item in gamepadRebinds)
                item.RemoveRebindsAndUpdateDisplay();
        }
    }
}