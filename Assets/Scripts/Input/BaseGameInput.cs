using UnityEngine.InputSystem;
using UnityEngine;

namespace MetroidDX.GameInput
{
    public class BaseGameInput : MonoBehaviour
    {
        private PlayerInput currentRef;
        private void Awake()
        {
            string rebinds = PlayerPrefs.GetString("rebinds", string.Empty);
            if (string.IsNullOrEmpty(rebinds)) return;
            currentRef = GameObject.FindObjectOfType<PlayerInput>();
            currentRef.actions.LoadBindingOverridesFromJson(rebinds);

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
        public void SaveBindings()
        {
            FindPlayerInput();
            string rebinds = currentRef.actions.SaveBindingOverridesAsJson();
            rebinds = rebinds.Replace("interactions", "");
            PlayerPrefs.SetString("rebinds", rebinds);
        }
    }
}
