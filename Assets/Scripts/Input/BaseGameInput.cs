using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;

namespace MetroidDX.GameInput
{
    public class BaseGameInput : MonoBehaviour
    {
        public static BaseGameInput current;
        [SerializeField] PlayerInput playerInput;
        private void Awake()
        {
            if (current == null)
            {
                current = this;
                DontDestroyOnLoad(this);
                string rebinds = PlayerPrefs.GetString("rebinds", string.Empty);
                if (string.IsNullOrEmpty(rebinds)) return;

                playerInput.actions.LoadBindingOverridesFromJson(rebinds);
            }
            else
            {
                Destroy(this);
            }
        }
        public InputActionMap GetActionMap(string actionMapName) => playerInput.actions.FindActionMap(actionMapName);
        public InputAction GetAction(string actionMapName) => playerInput.actions.FindAction(actionMapName);
        public void SaveBindings()
        {
            string rebinds = playerInput.actions.SaveBindingOverridesAsJson();
            rebinds = rebinds.Replace("interactions", "");
            PlayerPrefs.SetString("rebinds", rebinds);
        }
    }
}
