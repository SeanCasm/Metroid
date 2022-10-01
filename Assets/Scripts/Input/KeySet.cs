using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using MetroidDX.GameInput;

namespace MetroidDX.Game.UI
{
    public class KeySet : MonoBehaviour
    {
        [SerializeField] bool keyboardKey = true;
        [SerializeField] int compositeIndex = -1;
        [SerializeField] InputActionReference actionReference;
        private string actionTextAux;
        private const string text = "Waiting input...";
        private InputActionRebindingExtensions.RebindingOperation rebindingOperation;
        private bool binding;
        private TextMeshProUGUI keyText, actionText;
        public void Start()
        {
            actionText = gameObject.GetChild(0).GetComponent<TextMeshProUGUI>();
            keyText = gameObject.GetChild(1).GetComponent<TextMeshProUGUI>();
            keyText.text = BindToText();
        }

        private void OnDisable()
        {
            if (binding)
                rebindingOperation.Cancel();
        }

        public void SetKeyText()
        {
            keyText = gameObject.GetChild(1).GetComponent<TextMeshProUGUI>();
            keyText.text = BindToText();
        }

        public void StartRebindind()
        {
            if (!binding)
            {
                actionTextAux = actionText.text;
                actionText.text = text;
                PerformIR();
            }
        }
        private string BindToText()
        {
            return InputControlPath.ToHumanReadableString(
                actionReference.action.bindings[compositeIndex].effectivePath,
                InputControlPath.HumanReadableStringOptions.OmitDevice
            );
        }
        public void PerformIR()
        {
            binding = true;
            actionReference.action.Disable();
            if (keyboardKey)
            {
                rebindingOperation = actionReference.action.PerformInteractiveRebinding()
                .WithControlsExcluding("Mouse")
                .WithControlsExcluding("Gamepad").
                OnCancel(op => RebindCancel()).
                OnComplete(operation => RebindComplete()).
                Start();
            }
            else
            {
                rebindingOperation = actionReference.action.PerformInteractiveRebinding()
                .WithControlsExcluding("Mouse").
                WithControlsExcluding("Keyboard").
                OnCancel(op => RebindCancel()).
                OnComplete(operation => RebindComplete()).
                Start();
            }
        }
        private void RebindCancel()
        {
            binding = false;
            actionReference.action.Enable();
            keyText.text = BindToText();
            rebindingOperation.Dispose();
            actionText.text = actionTextAux;
        }
        private void RebindComplete()
        {
            binding = false;
            actionReference.action.Enable();
            keyText.text = BindToText();
            rebindingOperation.Dispose();
            actionText.text = actionTextAux;
            string rebinds = actionReference.action.SaveBindingOverridesAsJson();
            BaseGameInput.current.SaveBindings(rebinds);
        }
    }
}