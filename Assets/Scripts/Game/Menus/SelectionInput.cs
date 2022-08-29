using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace MetroidDX.Game.UI
{
    public class SelectionInput : MonoBehaviour
    {
        public static SelectionInput current;
        [SerializeField] TextMeshProUGUI backTextComponent, selectTextComponent;
        private void Awake()
        {
            current = this;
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
    }
}
