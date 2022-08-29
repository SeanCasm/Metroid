using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonItem : MonoBehaviour
{
    public int iD;
    [SerializeField] ButtonUtilities buttonEssentials;
    public bool selected { get; set; }
}
