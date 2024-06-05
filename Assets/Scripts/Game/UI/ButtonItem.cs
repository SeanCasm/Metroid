using MetroidDX.Events;
using MetroidDX.Scriptables;
using UnityEngine;

public class ButtonItem : MonoBehaviour
{
    [SerializeField] ItemInfo itemInfo;
    public bool selected { get; set; }
    public string ItemName => itemInfo.CodeItemName;
    /// <summary>
    /// Called from UI
    /// </summary>
    public void SetStatus()
    {
        PlayerEvents.current.ItemSwapSelection(ItemName);
    }
}
