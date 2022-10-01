using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Metroid;

namespace MetroidDX.GameInput
{

    public class PlayerControllerInput : MonoBehaviour
    {
        public static PlayerControllerInput instance;
        public bool lockFireInput { get; set; }
        public bool isTouchingStick { get; set; }
        private Dictionary<byte, Action> canceledUnscaledActions = new Dictionary<byte, Action>();
        public void AddToUnscaledActions(byte id, Action action) => canceledUnscaledActions[id] = action;
        private void Awake()
        {
            instance = this;
        }
        public void InvokeUnscaledActions()
        {
            foreach (var e in canceledUnscaledActions)
            {
                e.Value.Invoke();
            }
            canceledUnscaledActions.Clear();
        }
        public void EnableAndSetCallbacks(IPlayerActions callbacks)
        {
            BaseGameInput.current.inputClass.Player.SetCallbacks(callbacks);
            BaseGameInput.current.inputClass.Player.Enable();
        }
        public void Enable()
        {
            BaseGameInput.current.inputClass.Player.Enable();
        }
        public void Disable()
        {
            BaseGameInput.current.inputClass.Player.Disable();
        }
        // private CurrentDevice actualDevice;

        //         public void CurrentControlScheme(PlayerInput playerInput)
        //         {
        //             switch (playerInput.currentControlScheme)
        //             {
        //                 case "Gamepad":
        // #if UNITY_STANDALONE

        //                     RebindKeys.deviceType = CurrentDevice.Gamepad;
        //                     actualDevice = CurrentDevice.Gamepad;
        //                     controlPanel.text = "Gamepad options";
        //                     UIInputKeyHandler.current.SetInputKeys(InputControlPath.ToHumanReadableString(
        //                  GetBackEffectivePath(1),
        //                  InputControlPath.HumanReadableStringOptions.OmitDevice
        //              ), InputControlPath.ToHumanReadableString(GetSelectEffectivePath(1),
        //                  InputControlPath.HumanReadableStringOptions.OmitDevice));
        //                     keyCollection.ForEach(item =>
        //                        {
        //                            item.Start();
        //                            item.SetIndex(false);
        //                            item.SetKeyText();
        //                        });
        // #endif

        // #if UNITY_ANDROID
        //                 //touchpad.SetActive(false);
        //                 selectBack.SetActive(true);
        //                 inputButton.interactable = true;

        // #endif

        //                     break;
        // #if UNITY_STANDALONE
        //                 case "Keyboard&Mouse":
        //                     RebindKeys.deviceType = CurrentDevice.Keyboard;
        //                     actualDevice = CurrentDevice.Keyboard;
        //                     controlPanel.text = "Keyboard options";
        //                     keyCollection.ForEach(item =>
        //                     {
        //                         item.Start();
        //                         item.SetIndex(true);
        //                         item.SetKeyText();

        //                     });
        //                     UIInputKeyHandler.current.SetInputKeys(InputControlPath.ToHumanReadableString(
        //                 GetBackEffectivePath(0),
        //                 InputControlPath.HumanReadableStringOptions.OmitDevice
        //             ), InputControlPath.ToHumanReadableString(GetSelectEffectivePath(0),
        //                 InputControlPath.HumanReadableStringOptions.OmitDevice));

        //                     break;
        // #endif
        // #if UNITY_ANDROID
        //             case "Keyboard&Mouse":
        //                 if (RebindKeys.isEnable)
        //                 {
        //                     control.SetActive(false);
        //                     options.SetActive(true);
        //                     eventSystem.SetSelectedGameObject(options.GetChild(0));
        //                 }
        //                 inputButton.interactable = false;
        //                 touchpad.SetActive(true);
        //                 actualDevice = CurrentDevice.Touch;
        //                 selectBack.SetActive(false);
        //                 break;
        // #endif
        //             }
        //         }

    }
}
