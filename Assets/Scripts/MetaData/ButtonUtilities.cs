using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
public class ButtonUtilities : MonoBehaviour
{
    [SerializeField] ButtonItem[] buttonItems;
    [SerializeField] Color selected, unselected;
    [SerializeField] Sprite check, uncheck;
    public Dictionary<int, ButtonItem> buttons { get; set; }
    void Awake()
    {
        buttons = buttonItems.ToDictionary(x => x.iD, x => x);
    }
    public void SetButton(int iD, bool isSelected)
    {
        ButtonItem button = buttons[iD];
        button.gameObject.SetActive(true);
        if (isSelected)
        {
            button.GetComponent<Button>().image.color = selected;
            button.gameObject.GetChild(0).GetComponent<Image>().sprite = check;
            button.selected = true;
        }
        else
        {
            button.GetComponent<Button>().image.color = unselected;
            button.gameObject.GetChild(0).GetComponent<Image>().sprite = uncheck;
            button.selected = false;
        }
    }
}