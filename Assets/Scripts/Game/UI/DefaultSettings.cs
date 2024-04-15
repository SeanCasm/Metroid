using MetroidDX.Game.Config;
using UnityEngine;
using UnityEngine.UI;

namespace MetroidDX.Game.UI
{
    public class DefaultSettings : MonoBehaviour
    {
        [SerializeField]
        Button resetButton;
        [SerializeField] Settings audioSettings, video;
        [SerializeField]
        RebindKey[] keyboardRebinds, gamepadRebinds;
        System.Action ResetBindingAction;
        #region UI
        public void SetKeyboardBindingReset()
        {
            ResetBindingAction = ResetKeyboardBindings;
        }
        public void SetGamepadBindingReset()
        {
            ResetBindingAction = ResetGamepadBindings;
        }
        public void SetResetAudioConfig()
        {
            ResetBindingAction = audioSettings.Reset;
        }
        public void SetResetVideoConfig()
        {
            ResetBindingAction = video.Reset;
        }
        public void Reset()
        {
            ResetBindingAction?.Invoke();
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