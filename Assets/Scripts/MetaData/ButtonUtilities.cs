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
        buttons = buttonItems.ToDictionary(x => x.itemInfo.id, x => x);
        buttonItems.ForEach(b => b.gameObject.SetActive(false));
    }

    public void SetButton(int id, bool isSelected)
    {
        if (!buttons.ContainsKey(id))
            return;

        ButtonItem button = buttons[id];
        button.gameObject.SetActive(true);
        Button b = button.GetComponent<Button>();
        Image i = button.gameObject.GetChild(0).GetComponent<Image>();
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
    public void SetButton(int id)
    {
        if (!buttons.ContainsKey(id))
            return;

        ButtonItem button = buttons[id];
        button.gameObject.SetActive(true);
    }
}