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
        private Dictionary<byte, Action> canceledUnscaledActions = new Dictionary<byte, Action>();
        private void Awake()
        {
            instance = this;
        }
        public void AddToUnscaledActions(byte id, Action action)
        {
            canceledUnscaledActions[id] = action;
        }
        public void InvokeUnscaledActions()
        {
            foreach (KeyValuePair<byte, Action> e in canceledUnscaledActions)
                e.Value.Invoke();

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
        public void SetActiveJump(bool enabled)
        {
            if (enabled) BaseGameInput.current.inputClass.Player.Jump.Enable();
            else BaseGameInput.current.inputClass.Player.Jump.Disable();
        }
        public void SetActiveHorizontal(bool enabled)
        {
            if (enabled) BaseGameInput.current.inputClass.Player.Horizontal.Enable();
            else BaseGameInput.current.inputClass.Player.Horizontal.Disable();
        }
        public void Disable()
        {
            BaseGameInput.current.inputClass.Player.Disable();
        }
    }
}
