using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
public class ButtonUtilities : MonoBehaviour
{
    [SerializeField] List<ButtonItem> buttonItems;
    [SerializeField] Color selected, unselected;
    [SerializeField] Sprite check, uncheck;
    public Dictionary<int, ButtonItem> buttons { get; set; }
    void Awake()
    {
        buttons = buttonItems.ToDictionary(x => x.iD, x => x);
        buttonItems.ForEach(b => b.gameObject.SetActive(false));
    }
    public void SetButton(int iD, bool isSelected)
    {
        ButtonItem button = buttons[iD];
        button.gameObject.SetActive(true);
        Button b = button.GetComponent<Button>();
        Image i = button.GetComponent<Image>();
        if (isSelected)
        {
            b.image.color = selected;
            i.sprite = check;
            button.selected = true;
        }
        else
        {
            b.image.color = unselected;
            i.sprite = uncheck;
            button.selected = false;
        }
    }
}