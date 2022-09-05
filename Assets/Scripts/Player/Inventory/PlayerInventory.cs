using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Player.Health;
using MetroidDX.Data;
using MetroidDX.Player.Gun;
using MetroidDX.Player.Mechanincs;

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
        public static System.Action GravitySetted;
        public ButtonUtilities bUtilities { get => buttonEssentials; set => buttonEssentials = value; }
        public static System.Action GravityUnsetted;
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
                case 7: ChangeJumpForce(); break;
                case 8: SetSpeedBooster(); break;
                case 3: SetSuit(); break;
                case 6: gun.SetBombToPool(beams.bomb); break;
                case 9: SetSpaceJump(); break;
                case 5: SetScrewAttack(); break;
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
                case 5: SetScrewAttack(); break;
                case 9: SetSpaceJump(); break;
                case 4: SwapMorphItem(item); break;
            }
        }
        public void SwapMorphItem(bool active)
        {
            playerController.canMorph = active;
        }
        /// <summary>
        /// Checks if a item is selected.
        /// 0=charge beam, 1=ice beam, 2=spazer beam, 3=gravity suit, 4=morphball,
        /// 5=screw attack, 6=bomb,7=high jump, 8=speed booster, 9=gravity jump, 10=plasma </summary>
        /// <param name="itemID">item iD to search</param>
        public bool CheckItem(int itemID)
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
            {

                if (element.id != 4) AddToItems(element.id, element.selected);
                else
                {
                    buttonEssentials.SetButton(element.id, element.selected);
                }
            }
        }
        public void SetSuit()
        {
            if (CheckItem(3))
            {
                skin.SetGravitySuit();
                GravitySetted?.Invoke();
                touchpadHandler?.SwapSpriteSuits("gravity");
            }
            else
            {
                skin.SetPowerSuit();
                GravityUnsetted?.Invoke();
                touchpadHandler?.SwapSpriteSuits("power");
            }
        }

        public void SetSpaceJump()
        {
            if (CheckItem(9))
            {
                if (jumpController.CurrentJump == JumpType.Default) jumpController.CurrentJump = JumpType.Space;
                jumpController.SetGravityJump();
            }
            else
            {
                if (CheckItem(5)) jumpController.CurrentJump = JumpType.Screw;
                else jumpController.CurrentJump = JumpType.Default;
                jumpController.SetNormalJump();
            }
        }
        public void SetScrewAttack()
        {
            if (CheckItem(5))
            {
                if (jumpController.jumpType != JumpType.Screw) 
                    jumpController.CurrentJump = JumpType.Screw;
            }
            else
            {
                skin.SetScrewAttack(false);
                // if (jumpController.CurrentJump) playerHealth.invulnerable = false;

                if (CheckItem(9)) jumpController.CurrentJump = JumpType.Space;
                else jumpController.CurrentJump = JumpType.Default;
            }
        }

        public void ChangeJumpForce()
        {
            if (playerItems.ContainsKey(7))
            {
                jumpController.currentJumpForce = playerItems[7] ? baseData.jumpForceUp : baseData.jumpForce;
            }
        }
        public void SetSpeedBooster()
        {
            if (!CheckItem(8))
                playerRunning.SetSpeedToDefault();
            else
                playerRunning.SetSpeedToBooster();
        }

        #endregion
    }
}