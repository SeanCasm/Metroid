using MetroidDX.Player;
using MetroidDX.Scriptables;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MetroidDX.Game.UI
{
    [RequireComponent(typeof(EventTrigger))]
    /// <summary>
    /// Represents the buttons of notes menu to show item information.
    /// </summary>
    public class ItemSelectable : MonoBehaviour
    {
        [SerializeField] Image image;
        [SerializeField] TextMeshProUGUI buttonNameText;
        EventTrigger eventTrigger;
        public bool Collected { get; private set; }
        public string CodeItemName { get; private set; }
        private const string unkwownName = "unkwown";
        public void Init(ItemStatusOnInventory itemStatus, TextMeshProUGUI itemName, TextMeshProUGUI itemDescription)
        {
            ItemInfo itemInfo = itemStatus.scriptableObjectRef;

            CodeItemName = itemInfo.CodeItemName;
            Collected = itemStatus.IsOnPlayerInventory;

            eventTrigger = GetComponent<EventTrigger>();
            if (Collected)
            {
                WriteName(itemInfo.ItemName);
                ShowIcon(itemInfo.Icon);
                AddEventListener(itemInfo.ItemName, itemInfo.Description, itemName, itemDescription);
            }
            else
            {
                WriteName(unkwownName);
            }


        }
        private void AddEventListener(string itemName, string itemDescription, TextMeshProUGUI nameTextField, TextMeshProUGUI descriptionTextField)
        {
            EventTrigger.Entry entry = new();
            entry.eventID = EventTriggerType.Select;
            entry.callback.AddListener(
                data =>
                {
                    nameTextField.text = itemName;
                    descriptionTextField.text = itemDescription;
                }
            );
            eventTrigger.triggers.Add(entry);
        }
        private void WriteName(string itemName)
        {
            buttonNameText.text = itemName;
        }
        private void ShowIcon(Sprite sprite)
        {
            image.sprite = sprite;
        }
    }
}