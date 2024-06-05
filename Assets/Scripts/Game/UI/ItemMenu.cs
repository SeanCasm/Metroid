using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class ItemMenu : MonoBehaviour
{
    [SerializeField] List<ButtonItem> buttonItems;
    [SerializeField] Color selected, unselected;
    [SerializeField] Sprite check, uncheck;
    public Dictionary<string, ButtonItem> buttons { get; set; }
    void Awake()
    {
        buttons = buttonItems.ToDictionary(x => x.ItemName, x => x);
        buttonItems.ForEach(b => b.gameObject.SetActive(false));
    }

    public void UpdateButton(string itemName, bool isSelected)
    {
        if (!buttons.ContainsKey(itemName))
            return;

        ButtonItem button = buttons[itemName];
        Button b = button.GetComponent<Button>();
        Image i = button.gameObject.GetChild(0).GetComponent<Image>();
        button.selected = isSelected;
        if (isSelected)
        {
            b.image.color = selected;
            i.sprite = check;
        }
        else
        {
            b.image.color = unselected;
            i.sprite = uncheck;
        }
    }
    public void EnableButton(string id)
    {
        if (!buttons.ContainsKey(id))
            return;

        ButtonItem button = buttons[id];
        button.gameObject.SetActive(true);
    }
}