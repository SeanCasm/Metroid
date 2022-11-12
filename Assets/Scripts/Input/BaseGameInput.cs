using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MetroidDX.GameInput
{
    public class BaseGameInput : MonoBehaviour
    {
        public static BaseGameInput current;
        public Metroid inputClass { get; private set; }
        private void Awake()
        {
            if (current == null)
            {
                current = this;
                DontDestroyOnLoad(this);
                inputClass = new Metroid();
                if (PlayerPrefs.HasKey("rebinds"))
                    inputClass.LoadBindingOverridesFromJson(PlayerPrefs.GetString("rebinds"));
            }
            else
            {
                Destroy(this);
            }
        }
        public void ResetBindings()
        {
            inputClass.RemoveAllBindingOverrides();
        }
        public void SaveBindings(string rebinds)
        {
            PlayerPrefs.SetString("rebinds", rebinds);
            inputClass.LoadBindingOverridesFromJson(PlayerPrefs.GetString("rebinds"));
        }
    }
}
