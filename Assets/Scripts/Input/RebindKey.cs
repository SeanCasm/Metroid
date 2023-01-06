using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using MetroidDX.GameInput;
using static UnityEngine.InputSystem.InputActionRebindingExtensions;

namespace MetroidDX.Game.UI
{
    public class RebindKey : MonoBehaviour
    {
        [SerializeField] bool keyboardKey = true;
        [SerializeField] int compositeIndex, compositeIndexUI = -1;
        [SerializeField] InputActionReference[] duplicates;
        public InputActionReference actionReference;
        private string actionTextAux;
        private const string text = "Waiting input...";
        private InputActionRebindingExtensions.RebindingOperation rebindingOperation;
        private bool binding, prevDisabled;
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

        public void StartRebinding()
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
            prevDisabled = actionReference.action.actionMap.enabled == false;
            actionReference.action.Disable();
            if (keyboardKey)
            {
                rebindingOperation = actionReference.action.PerformInteractiveRebinding(compositeIndex)
                .WithControlsExcluding("Mouse")
                .WithControlsExcluding("Gamepad").
                OnMatchWaitForAnother(.1f).
                OnCancel(op => RebindCancel()).
                OnComplete(operation => RebindComplete(operation)).
                Start();
            }
            else
            {
                rebindingOperation = actionReference.action.PerformInteractiveRebinding(compositeIndex).
                WithControlsExcluding("Mouse").
                WithControlsExcluding("Keyboard").
                OnMatchWaitForAnother(.1f).
                OnCancel(op => RebindCancel()).
                OnComplete(operation => RebindComplete(operation)).
                Start();
            }
        }
        private void OnMatch(RebindingOperation op)
        {
            op.Cancel();
            StartRebinding();
        }
        private void RebindCancel()
        {
            binding = false;
            actionReference.action.Enable();
            keyText.text = BindToText();
            rebindingOperation.Dispose();
            actionText.text = actionTextAux;
        }

        private void RebindComplete(RebindingOperation op)
        {
            binding = false;
            if (!prevDisabled)
                actionReference.action.Enable();
            keyText.text = BindToText();
            string path = rebindingOperation.selectedControl.path;
            if (duplicates.Length > 0 && duplicates != null)
                foreach (InputActionReference i in duplicates)
                {
                    if (i.action.enabled)
                        i.action.Disable();

                    if (compositeIndexUI == -1)
                        i.action.ApplyBindingOverride(compositeIndex, path);
                    else
                        i.action.ApplyBindingOverride(compositeIndexUI, path);


                    if (!i.action.enabled)
                        i.action.Enable();
                }

            rebindingOperation.Dispose();
            actionText.text = actionTextAux;
            BaseGameInput.current.SaveBindings();
        }
        public void RemoveRebindsAndUpdateDisplay()
        {
            actionReference.action.RemoveAllBindingOverrides();
            keyText.text = BindToText();
            PlayerPrefs.DeleteKey("rebinds");
        }
    }
}