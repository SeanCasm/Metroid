using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MetroidDX.Game.UI
{
    public class SelectionKeys : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI backTextComponent, selectTextComponent;
        [SerializeField] InputActionReference select, back;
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
            string s = InputControlPath.ToHumanReadableString(select.action.bindings[i].effectivePath);
            string b = InputControlPath.ToHumanReadableString(back.action.bindings[i].effectivePath);
            s = GetKey(s);
            b = GetKey(b);
            SetInputKeys(b, s);
        }
        private string GetKey(string s)
        {
            int lastSpace = s.LastIndexOf(" ");
            return s.Remove(lastSpace, s.Length - lastSpace);
        }
        public void SetInputKeyBack(string inputText)
        {
            backTextComponent.text = "[" + inputText + "] Back";
        }
        public void SetInputKeysSelect(string inputText)
        {
            selectTextComponent.text = $"[{inputText}] Select";
        }
        public void SetInputKeys(string back, string select)
        {
            backTextComponent.text = $"[{back}] Back";
            selectTextComponent.text = $"[{select}] Select";
        }
        private void SetInputKeys(char back, char select)
        {
            backTextComponent.text = $"[{back}] Back";
            selectTextComponent.text = $"[{select}] Select";
        }
    }
}
