using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonItem : MonoBehaviour
{
    [SerializeField] ButtonUtilities buttonEssentials;
    public ItemInfo itemInfo;
    public bool selected { get; set; }
    /// <summary>
    /// Called from UI
    /// </summary>
    public void SetStatus()
    {
        buttonEssentials.SetButton(itemInfo.id, !selected);
    }
}
