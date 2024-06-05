using System;
using MetroidDX.Scriptables;

namespace MetroidDX.Player
{
    /// <summary>
    /// Handles item data for save and modify values, to avoid item information scriptable objects modification.
    /// </summary>
    [Serializable]
    public class ItemStatusOnInventory
    {
        public bool IsCurrentlySelected { get; private set; }
        public bool IsOnPlayerInventory { get; private set; }
        /// <summary>
        /// To refer item information data from his respective scriptable object, to avoid data modification.
        /// </summary>
        [NonSerialized]
        public readonly ItemInfo scriptableObjectRef;

        public ItemStatusOnInventory(ItemInfo scriptableObjectReference)
        {
            IsCurrentlySelected = scriptableObjectReference.Selected;
            IsOnPlayerInventory = scriptableObjectReference.Collected;
            this.scriptableObjectRef = scriptableObjectReference;
        }
        public void Select(bool isSelected)
        {
            IsCurrentlySelected = isSelected;
        }
        public void AddToInventory()
        {
            IsOnPlayerInventory = true;
        }
    }
}