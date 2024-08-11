using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MetroidDX.Game.UI
{
    /// <summary>
    /// Attached in every canvas from input keys to update the text components after a key rebind event
    /// </summary>
    public class InputTextUpdater : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI backTextComponent, selectTextComponent, markerTextComponent, mapZoomTextComponent;
        [SerializeField] InputActionReference select, back, marker, mapZoom;
        [SerializeField] string customInputMessage = "Select";
        public void UpdateCustomMessageForSelect(string newMessage)
        {
            customInputMessage = newMessage;
            string keyText = selectTextComponent.text.Split(" ")[0];
            selectTextComponent.text = $"{keyText} {customInputMessage}";
        }
        private void OnEnable()
        {
            InputSystem.onActionChange += OnActionChange;
        }

        private void OnActionChange(object action, InputActionChange change)
        {
            if (change == InputActionChange.ActionPerformed)
            {
                InputAction act = action as InputAction;
                InputDevice lastUsedDevice = act.activeControl.device;
                if (lastUsedDevice.displayName == "Keyboard")
                    ConfigKeys(0);
                else if (lastUsedDevice.displayName == "Gamepad" || lastUsedDevice.displayName == "Wireless Controller")
                    ConfigKeys(1);
            }
        }
        private void ConfigKeys(int i = 0)
        {
            if (select != null)
            {
                string s = InputControlPath.ToHumanReadableString(select.action.bindings[i].effectivePath);
                s = GetKey(s);
                SetInputKeysSelect(s);
            }
            if (back != null)
            {
                string b = InputControlPath.ToHumanReadableString(back.action.bindings[i].effectivePath);
                b = GetKey(b);
                SetInputKeyBack(b);
            }
            if (marker != null)
            {
                string b = InputControlPath.ToHumanReadableString(marker.action.bindings[i].effectivePath);
                b = GetKey(b);
                SetInputKeyMarker(b);
            }
            if (mapZoom != null)
            {
                string positive = InputControlPath.ToHumanReadableString(mapZoom.action.bindings[i + 1].effectivePath);
                string negative = InputControlPath.ToHumanReadableString(mapZoom.action.bindings[i + 3].effectivePath);
                positive = GetKey(positive);
                negative = GetKey(negative);
                SetInputKeyMapZoom(positive, negative);
            }
        }
        private string GetKey(string s)
        {
            int lastSpace = s.LastIndexOf(" ");
            return s.Remove(lastSpace, s.Length - lastSpace);
        }
        public void SetInputKeyMapZoom(string positiveText, string negativeText)
        {
            mapZoomTextComponent.text = $"[{positiveText}/{negativeText}] Zoom in/out";
        }
        public void SetInputKeyMarker(string inputText)
        {
            markerTextComponent.text = "[" + inputText + "] Toggle marker";
        }
        public void SetInputKeyBack(string inputText)
        {
            backTextComponent.text = "[" + inputText + "] Back";
        }
        public void SetInputKeysSelect(string inputText)
        {
            selectTextComponent.text = $"[{inputText}] {customInputMessage}";
        }
        public void SetInputKeys(string back, string select)
        {
            backTextComponent.text = $"[{back}] Back";

            selectTextComponent.text = $"[{select}] {customInputMessage}";
        }
    }
}
