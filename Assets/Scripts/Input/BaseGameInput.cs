using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using MetroidDX.Events;

namespace MetroidDX.GameInput
{
    public class BaseGameInput : MonoBehaviour
    {
        public static BaseGameInput current;
        private PlayerInput currentRef;
        private void Awake()
        {
            if (current == null)
            {
                current = this;
                DontDestroyOnLoad(this);
                string rebinds = PlayerPrefs.GetString("rebinds", string.Empty);
                if (string.IsNullOrEmpty(rebinds)) return;
                currentRef = GameObject.FindObjectOfType<PlayerInput>();
                currentRef.actions.LoadBindingOverridesFromJson(rebinds);
            }
            else
            {
                Destroy(this);
            }
        }
        private void FindPlayerInput()
        {
            if (!currentRef)
                currentRef = GameObject.FindObjectOfType<PlayerInput>();
        }
        public InputActionMap GetActionMap(string actionMapName)
        {
            FindPlayerInput();
            return currentRef.actions.FindActionMap(actionMapName);
        }
        public InputAction GetAction(string actionMapName)
        {

            FindPlayerInput();
            return currentRef.actions.FindAction(actionMapName);
        }
        public void SaveBindings()
        {
            FindPlayerInput();
            string rebinds = currentRef.actions.SaveBindingOverridesAsJson();
            rebinds = rebinds.Replace("interactions", "");
            PlayerPrefs.SetString("rebinds", rebinds);
        }
    }
}
