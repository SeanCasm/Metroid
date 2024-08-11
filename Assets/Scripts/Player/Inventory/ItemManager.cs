using System.Collections.Generic;
using System.Linq;
using MetroidDX.Game.UI;
using MetroidDX.Scriptables;
using UnityEngine;
namespace MetroidDX.Player
{
    /// <summary>
    /// Handles all the item search methods, it is located in the gameplay scene
    /// </summary>
    public class ItemManager : MonoBehaviour
    {
        [SerializeField] ItemInfo[] items;
        [SerializeField] ItemMenu panelItemMenu;
        [SerializeField] NotesMenu notesMenu;
        int defaultItems = 4;
        public SortedDictionary<ItemInfo.Group, List<ItemStatusOnInventory>> GroupedItems { get; private set; } = new();
        public Dictionary<string, ItemInfo> AllItemsInfo { get; private set; } = new();
        public Dictionary<string, AmmoInfo> AmmunitionInfo { get; private set; } = new();
        public Dictionary<string, BeamInfo> BeamInfo { get; private set; } = new();
        public Dictionary<string, ItemStatusOnInventory> ItemsStatus { get; private set; } = new();
        private void OnEnable()
        {
            MapItems();
        }
        public int GetCollectedItemsCount() => ItemsStatus.Count(i => i.Value.IsOnPlayerInventory) - defaultItems;
        public void CollectItemFirstTime(string itemName, bool select)
        {
            ItemStatusOnInventory item = ItemsStatus[itemName];
            item.AddToInventory();
            item.Select(select);

            ItemsStatus[itemName] = item;

            panelItemMenu.EnableButton(itemName);
            UpdateItemButtonSelection(itemName, item.IsCurrentlySelected);
            notesMenu.AddItem(item);
        }
        public void CollectReserve(string reserveName, bool select, bool isLocked)
        {
            ItemStatusOnInventory item = ItemsStatus[reserveName];
            if (item.IsOnPlayerInventory)
                return;

            if (isLocked)
                return;

            item.AddToInventory();
            item.Select(select);

            ItemsStatus[reserveName] = item;
            notesMenu.AddItem(item);
        }
        public bool SwapSelection(string itemName)
        {
            ItemStatusOnInventory status = ItemsStatus[itemName];

            status.Select(!status.IsCurrentlySelected);

            ItemsStatus[itemName] = status;
            UpdateItemButtonSelection(itemName, status.IsCurrentlySelected);

            return status.IsCurrentlySelected;
        }
        public GameObject GetAmmunitionPrefab(string itemName)
        {
            if (AmmunitionInfo.TryGetValue(itemName, out var item))
            {
                return item.prefab;
            }
            throw new KeyNotFoundException($"Prefab for ammunition named {itemName} not found.");
        }
        public GameObject GetBeamPrefab(string itemName, bool isChargedVersion = false)
        {
            bool itemExists = BeamInfo.TryGetValue(itemName, out BeamInfo info);

            if (!itemExists)
                throw new KeyNotFoundException($"Prefab for beam named {itemName} not found.");

            return isChargedVersion ? info.chargedPrefab : info.prefab;
        }
        public bool HasItemSelected(string name) => ItemsStatus[name].IsCurrentlySelected;
        public bool HasItemCollected(string name) => ItemsStatus[name].IsOnPlayerInventory;
        public List<ItemStatusOnInventory> GetItemsByCategory(ItemInfo.Group category)
        {
            if (GroupedItems.ContainsKey(category))
            {
                return GroupedItems[category];
            }
            return new List<ItemStatusOnInventory>();
        }
        public string[] UnselectIncompatibleItems(string itemName, bool isBeingSelected)
        {
            List<string> unselectedItemsIds = new();
            ItemStatusOnInventory itemStatus = ItemsStatus[itemName];
            if (isBeingSelected)
            {
                var incs = itemStatus.scriptableObjectRef.Incompatibilities;
                for (int i = 0; i < incs.Length; i++)
                {
                    var incItem = ItemsStatus[incs[i].CodeItemName];
                    if (incItem.IsCurrentlySelected)
                    {
                        unselectedItemsIds.Add(incs[i].CodeItemName);
                        incItem.Select(false);
                        UpdateItemButtonSelection(incs[i].CodeItemName, false);
                    }
                }
            }
            return unselectedItemsIds.ToArray();
        }
        void UpdateItemButtonSelection(string itemName, bool selected)
        {
            panelItemMenu.UpdateButton(itemName, selected);
        }
        void MapItems()
        {
            ItemsStatus = items.ToDictionary(x => x.CodeItemName, v => new ItemStatusOnInventory(v));
            AllItemsInfo = items.ToDictionary(x => x.CodeItemName, z => z);
            AmmunitionInfo = AllItemsInfo
                    .Where(x => x.Value.Category == ItemInfo.Group.Weapon && x.Value is AmmoInfo)
                    .ToDictionary(x => x.Key, z => (AmmoInfo)z.Value);

            BeamInfo = AllItemsInfo
                .Where(x => x.Value.Category == ItemInfo.Group.Beam && x.Value is BeamInfo)
                .ToDictionary(x => x.Key, z => (BeamInfo)z.Value);

            ItemsStatus.GroupBy(x => x.Value.scriptableObjectRef.Category);
            defaultItems = items.Count(x => x.Collected);
            GroupItems();
        }
        void GroupItems()
        {
            foreach (ItemInfo.Group group in System.Enum.GetValues(typeof(ItemInfo.Group)))
            {
                var itemsByCategory = ItemsStatus.Values.Where(x => x.scriptableObjectRef.Category == group).ToList();
                GroupedItems.Add(group, itemsByCategory);
            }
        }
    }
}