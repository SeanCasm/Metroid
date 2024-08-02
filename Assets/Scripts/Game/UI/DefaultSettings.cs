using MetroidDX.Game.Config;
using UnityEngine;
namespace MetroidDX.Game.UI
{
    public class DefaultSettings : MonoBehaviour
    {
        [SerializeField] Settings audioSettings, video;
        [SerializeField] UISettings uiSettings;
        [SerializeField]
        RebindKey[] keyboardRebinds, gamepadRebinds;
        System.Action ResetBindingAction;
        #region UI
        public void SetMapScaleReset()
        {
            ResetBindingAction = uiSettings.Reset;
        }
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