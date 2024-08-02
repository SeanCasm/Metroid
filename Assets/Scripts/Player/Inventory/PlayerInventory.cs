using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Data;
using MetroidDX.Events;
using UnityEngine.Events;
using MetroidDX.Scriptables;

namespace MetroidDX.Player
{
    public class PlayerInventory : MonoBehaviour, IDataLoader
    {

        #region Properties
        [SerializeField] HandCannon gun;
        [SerializeField] SkinSwapper skin;
        [SerializeField] PlayerController playerController;

        [SerializeField] UnityEvent<bool> onAquaPiercerPickedUp;
        [SerializeField] UnityEvent<bool> onSpaceJumpPickedUp, onScrewAttackPickedUp, onBootsSelectionChange, onDashSelectionChange;
        [SerializeField] UnityEvent<bool> onMorphShieldChange;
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
        public int GetCollectedItemsCount() => itemManager.GetCollectedItemsCount();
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
                case "gravity_suit": SetGravitySuit(isSelected); break;
                case "screw_attack": SetScrewAttack(isSelected); break;
                case "space_jump": SetSpaceJump(isSelected); break;
                case "speed_booster": SetSpeedBooster(isSelected); break;
                case "morph_shield": SetMorphShield(isSelected); break;
                case "varia_suit": SetVariaSuit(isSelected); break;
                case "aqua_piercer": SetAquaPiercer(isSelected); break;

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
            gun.EnableCharge(isSelected);
        }
        public void SetIce(bool isSelected)
        {
            bool isSpazerSelected = HasItemSelected("spazer_beam");
            if (isSelected)
            {
                if (isSpazerSelected)
                    gun.DisableAmmunitionSelectedAndSelectBeam("ice_spazer_beam");
                else
                    gun.DisableAmmunitionSelectedAndSelectBeam("ice_beam");
            }
            else
            {
                if (isSpazerSelected)
                    gun.DisableAmmunitionSelectedAndSelectBeam("spazer_beam");
                else
                    gun.DisableAmmunitionSelectedAndSelectBeam("small_beam");
            }
        }
        public void SetSpazer(bool isSelected)
        {
            bool isIceSelected = HasItemSelected("ice_beam");
            if (isSelected)
            {
                if (isIceSelected)
                    gun.DisableAmmunitionSelectedAndSelectBeam("ice_spazer_beam");
                else
                    gun.DisableAmmunitionSelectedAndSelectBeam("spazer_beam");
            }
            else
            {
                if (isIceSelected)
                    gun.DisableAmmunitionSelectedAndSelectBeam("ice_beam");
                else
                    gun.DisableAmmunitionSelectedAndSelectBeam("small_beam");
            }
        }
        void SetBomb(bool isSelected)
        {
            gun.SetBombToPool(isSelected);
        }
        void SetDash(bool isSelected)
        {
            onDashSelectionChange?.Invoke(isSelected);
        }
        public void SetMorphShield(bool isSelected)
        {
            onMorphShieldChange?.Invoke(isSelected);
        }
        public bool HasItemSelected(string itemName)
        {
            return itemManager.HasItemSelected(itemName);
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
        public void SetAquaPiercer(bool isSelected)
        {
            onAquaPiercerPickedUp?.Invoke(isSelected);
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