using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace MetroidDX.Game.UI
{
    public class DeviceBinding : MonoBehaviour
    {
        [SerializeField] Button gamepadBinding, keyboardBinding;
        [SerializeField] GameObject gamepadBindingPanel, keyboardBindingPanel;
        [SerializeField] GameObject options;
        private void OnEnable()
        {
            StartCoroutine("CheckForConnectedInputs");
        }
        private void OnDisable()
        {
            StopAllCoroutines();
        }
        IEnumerator CheckForConnectedInputs()
        {
            while (true)
            {
                if (options.activeSelf
                    || keyboardBindingPanel.activeSelf
                    || gamepadBindingPanel.activeSelf)
                {
                    var allGamepads = Gamepad.all;
                    Keyboard keyboard = Keyboard.current;

                    bool anyKeyboard = keyboard != null;
                    keyboardBinding.interactable = anyKeyboard;
                    if (keyboardBindingPanel.activeSelf && !anyKeyboard)
                    {
                        options.SetActive(true);
                        keyboardBindingPanel.SetActive(false);
                    }

                    bool anyGamepad = allGamepads.Count > 0;
                    gamepadBinding.interactable = anyGamepad;
                    if (gamepadBindingPanel.activeSelf && !anyGamepad)
                    {
                        options.SetActive(true);
                        gamepadBindingPanel.SetActive(false);
                    }
                }

                yield return new WaitForSecondsRealtime(.5f);
            }
        }
    }
}