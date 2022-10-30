using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Player.Health;
using MetroidDX.Data;
using MetroidDX.Player.Gun;
using MetroidDX.Player.Habilities;
using MetroidDX.Events;

namespace MetroidDX.Player.Inventory
{
    public class PlayerInventory : MonoBehaviour, IDataLoader
    {

        #region Properties
        [SerializeField] Beams beams;
        [SerializeField] BaseData baseData;
        [SerializeField] ButtonUtilities buttonEssentials;
        [SerializeField] HandCannon gun;
        [SerializeField] SkinSwapper skin;
        [SerializeField] PlayerHealth playerHealth;
        [SerializeField] TouchpadHandler touchpadHandler;
        [SerializeField] PlayerRunning playerRunning;
        [SerializeField] PlayerController playerController;
        public ButtonUtilities bUtilities { get => buttonEssentials; set => buttonEssentials = value; }
        private GameData data;
        private JumpController jumpController;
        public Dictionary<int, bool> playerItems { get; set; } = new Dictionary<int, bool>();
        public List<int> reserveIdentifiers { get; set; } = new List<int>();
        #endregion
        #region Unity methods

        void Start()
        {
            jumpController = GetComponent<JumpController>();
        }
        #endregion
        #region Public methods
        public void LoadDefaultData()
        {
            baseData.SetInventoryData(this);
        }
        public void AddToItems(int id, bool selected)
        {
            playerItems.Add(id, selected);
            switch (id)
            {
                case 1: DisablePlasma(); break;
                case 2: DisablePlasma(); break;
                case 3: SetSuit(); break;
                case 4: SetStickyBall(selected); break;
                case 5: SetScrewAttack(); break;
                case 6: gun.SetBombToPool(beams.bomb); break;
                case 7: ChangeJumpForce(); break;
                case 8: SetSpeedBooster(); break;
                case 9: SetSpaceJump(); break;
                case 10: DisableSpazerAndIce(); break;
            }
            buttonEssentials.SetButton(id, selected);
            gun.DisableAndSetBeam(id);
        }
        //Called from a onClick event
        public void SetSelectedItems(int itemID)
        {
            bool item = playerItems[itemID];
            buttonEssentials.SetButton(itemID, item = !item);
            playerItems[itemID] = item;
            switch (itemID)
            {
                case 4: SetStickyBall(item); break;
                case 5: SetScrewAttack(); break;
                case 9: SetSpaceJump(); break;
            }
        }
        private void SetStickyBall(bool enabled)
        {
            playerController.canStick = enabled;
        }
        /// <summary>
        /// Disable plasma beam from ice or spazer beam selection UI.
        /// </summary>
        public void DisablePlasma()
        {
            if (playerItems.ContainsKey(10))
            {
                playerItems[10] = false;
                buttonEssentials.SetButton(10, false);
            }
        }
        /// <summary>
        /// Disable spazer and ice beam when plasma is selected in UI.
        /// </summary>
        public void DisableSpazerAndIce()
        {
            if (playerItems.ContainsKey(1))
            {
                playerItems[1] = false;
                buttonEssentials.SetButton(1, false);
            }
            if (playerItems.ContainsKey(2))
            {
                playerItems[2] = false;
                buttonEssentials.SetButton(2, false);
            }
        }
        /// <summary>
        /// Checks if a item is selected.
        /// 0=charge beam, 1=ice beam, 2=spazer beam, 3=gravity suit, 4=morphball,
        /// 5=screw attack, 6=bomb,7=high jump, 8=speed booster, 9=gravity jump, 10=plasma </summary>
        /// <param name="itemID">item iD to search</param>
        public bool ItemIsSelected(int itemID)
        {
            if (playerItems.ContainsKey(itemID))
            {
                bool selected = playerItems[itemID];
                return selected ? true : false;
            }
            else return false;
        }

        public void LoadInventory(GameData data)
        {
            this.data = data;
            reserveIdentifiers = new List<int>(data.reserve);
            foreach ((int id, bool selected) element in data.items)
                AddToItems(element.id, element.selected);
        }
        public void SetSuit()
        {
            if (ItemIsSelected(3))
            {
                skin.SetGravitySuit();
                playerController.RecoverSpeed();
                PlayerEvents.current.Gravity(true);
                touchpadHandler?.SwapSpriteSuits("gravity");
            }
            else
            {
                skin.SetPowerSuit();
                PlayerEvents.current.Gravity(false);
                touchpadHandler?.SwapSpriteSuits("power");
            }
        }

        public void SetSpaceJump()
        {
            if (ItemIsSelected(9))
                jumpController.EnableSpace();
            else
                jumpController.DisableSpace();
        }
        public void SetScrewAttack()
        {
            if (ItemIsSelected(5))
                jumpController.EnableScrew();
            else
                jumpController.DisableScrew();
        }

        public void ChangeJumpForce()
        {
            if (playerItems.ContainsKey(7))
                jumpController.ChangeJumpForce();
        }
        public void SetSpeedBooster()
        {
            if (!ItemIsSelected(8))
                playerRunning.SetSpeedToDefault();
            else
                playerRunning.SetSpeedToBooster();
        }

        #endregion
    }
}