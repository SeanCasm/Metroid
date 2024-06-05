using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Data;
using MetroidDX.Events;
using UnityEngine.Events;
using MetroidDX.Scriptables;

namespace MetroidDX.Player
{
    //TODO: CONTINUE the item update behaviour
    public class PlayerInventory : MonoBehaviour, IDataLoader
    {

        #region Properties
        [SerializeField] HandCannon gun;
        [SerializeField] SkinSwapper skin;
        [SerializeField] PlayerController playerController;
        [SerializeField]
        [Tooltip("Enables UI cooldown gameobject")]
        UnityEvent<bool> onSpaceJumpPickedUp, onScrewAttackPickedUp, onDashPickedUp, onBootsSelectionChange, onDashSelectionChange;
        [SerializeField] ItemManager itemManager;
        public List<int> Reserves { get; set; } = new List<int>();
        #endregion
        #region Unity methods
        private void OnEnable()
        {
            PlayerEvents.current.OnItemSwapSelection += UpdateItem;
        }
        private void OnDisable()
        {
            PlayerEvents.current.OnItemSwapSelection -= UpdateItem;
        }
        #endregion
        #region Public methods
        public Dictionary<string, ItemStatusOnInventory> GetItemStatuses()
        {
            return itemManager.ItemsStatus;
        }
        public bool ContainsReserve(int positionHash) => Reserves.Contains(positionHash);
        public bool ContainsItem(string itemName) => itemManager.HasItemCollected(itemName);
        public void AddReserve(int positionHash) => Reserves.Add(positionHash);
        public void AddItem(string itemName, bool selected)
        {
            itemManager.CollectItemFirstTime(itemName, selected);
            string[] unselectedItems = itemManager.UnselectIncompatibleItems(itemName, selected);
            HandleUnselectedItems(unselectedItems);
            HandleItemStatusUpdate(itemName, selected);
        }
        /// <summary>
        /// Called from items menu UI
        /// </summary>
        /// <param name="id"></param>
        public void UpdateItem(string itemName)
        {
            bool isSelected = itemManager.SwapSelection(itemName);
            string[] unselectedItems = itemManager.UnselectIncompatibleItems(itemName, isSelected);
            HandleUnselectedItems(unselectedItems);
            HandleItemStatusUpdate(itemName, isSelected);
        }
        void HandleUnselectedItems(string[] unselectedItems)
        {
            for (int i = 0; i < unselectedItems.Length; i++)
            {
                string itemName = unselectedItems[i];
                if (itemName == "dash")
                    onDashSelectionChange?.Invoke(false);
                else if (itemName == "space_jump")
                    onSpaceJumpPickedUp?.Invoke(false);
            }
        }
        void HandleItemStatusUpdate(string itemName, bool isSelected)
        {
            switch (itemName)
            {
                case "high_jump": ChangeJumpForce(isSelected); break;
                case "charge_beam": SetCharge(isSelected); break;
                case "dash": SetDash(isSelected); break;
                case "hyper_suit": SetAlphaSuit(isSelected); break;
                case "gravity_beam": SetGravitySuit(isSelected); break;
                case "screw_attack": SetScrewAttack(isSelected); break;
                case "space_jump": SetSpaceJump(isSelected); break;
                case "speed_booster": SetSpeedBooster(isSelected); break;
                case "sticky_ball": SetStickyBall(isSelected); break;
                case "varia_suit": SetVariaSuit(isSelected); break;

                case "ice_beam": SetIce(isSelected); break;
                case "spazer_beam": SetSpazer(isSelected); break;
                case "plasma_beam": SetPlasma(isSelected); break;
                case "bomb": SetBomb(isSelected); break;
            }
        }
        public void SetPlasma(bool isSelected)
        {
            if (isSelected)
                gun.DisableAmmunitionSelectedAndSelectBeam("plasma_beam");
        }
        public void SetCharge(bool isSelected)
        {
            if (isSelected)
                gun.DisableAmmunitionSelectedAndSelectBeam("charge_beam");
        }
        public void SetIce(bool isSelected)
        {
            if (isSelected)
                gun.DisableAmmunitionSelectedAndSelectBeam("ice_beam");
        }
        public void SetSpazer(bool isSelected)
        {
            gun.UpdateSpazerMode(isSelected);
        }
        void SetBomb(bool isSelected)
        {
            if (isSelected)
                gun.SetBombToPool();
        }
        void SetDash(bool isSelected)
        {
            onDashSelectionChange?.Invoke(isSelected);
        }
        public void SetStickyBall(bool isSelected)
        {
            playerController.CanStick = isSelected;
        }
        public bool ItemIsSelected(string itemName)
        {
            return itemManager.HasItemCollected(itemName);
        }
        public void SetGravitySuit(bool isSelected)
        {
            skin.SetGravitySuit(isSelected);
        }
        public void SetAlphaSuit(bool isSelected)
        {
            skin.SetHyperSuit(isSelected);
        }
        public void SetVariaSuit(bool isSelected)
        {
            skin.SetVariaSuit(isSelected);
        }
        public void SetSpaceJump(bool isSelected)
        {
            onSpaceJumpPickedUp?.Invoke(isSelected);
        }
        public void SetScrewAttack(bool isSelected)
        {
            onScrewAttackPickedUp?.Invoke(isSelected);
        }

        public void ChangeJumpForce(bool isSelected)
        {
            onBootsSelectionChange?.Invoke(isSelected);
        }
        public void SetSpeedBooster(bool isSelected)
        {
            if (isSelected)
                playerController.SetSpeedToBooster();
            else
                playerController.SetSpeedToDefault();
        }

        public void LoadDefaultData(BaseData baseData)
        {
            ItemInfo[] itemInfos = baseData.GetInventoryDefaultData();

            foreach (var item in itemInfos)
                AddItem(item.CodeItemName, true);
        }

        public void LoadFromSaveFileData(PersistentData data)
        {
            Reserves = new List<int>(data.reserves);
            foreach (var item in data.items)
            {
                if (item.Value.IsOnPlayerInventory)
                {
                    AddItem(item.Key, item.Value.IsCurrentlySelected);
                }
            }
        }

        #endregion
    }
}