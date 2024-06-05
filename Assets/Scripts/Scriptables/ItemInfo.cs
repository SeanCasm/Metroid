using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Scriptables
{
    [CreateAssetMenu(fileName = "new ItemInfo", menuName = "ScriptableObjects/Items/Item")]
    /// <summary>
    /// Helps to gatter data about the player items on the game, this data is copied 
    /// to a serializable class for saving and reference.
    /// </summary>
    public class ItemInfo : ScriptableObject
    {
        [Tooltip("Specifies a name to using as unique id for search in code.")]
        [SerializeField] string codeItemName = "example_item_name";
        [SerializeField] Group category;
        [SerializeField] Sprite icon;
        [Multiline(5)]
        [SerializeField] string description = "Sample description here...";
        [SerializeField] string itemName = "Name here";
        [SerializeField] bool collected = false;
        [SerializeField] bool selected = false;
        [SerializeField] List<ItemInfo> incompatibilities = new();
        public Sprite Icon => icon;
        public ItemInfo[] Incompatibilities => incompatibilities.ToArray();
        public string Description => description;
        public string ItemName => itemName;
        public string CodeItemName => codeItemName;
        public bool Collected => collected;
        public bool Selected => selected;
        public Group Category => category;
        public enum Group
        {
            Suit, Beam, Weapon, Hability, Reserve, Card
        }
    }
}