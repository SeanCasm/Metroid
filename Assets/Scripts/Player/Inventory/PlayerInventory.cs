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
        public bool ContainsReserve(int id) => reserveIdentifiers.Contains(id);
        public bool ContainsItem(int id) => playerItems.ContainsKey(id);
        public void AddReserve(int id) => reserveIdentifiers.Add(id);
        public void AddItem(int id, bool selected = true)
        {
            playerItems.Add(id, !selected);
            switch (id)
            {
                case 0: SetCharge(); break;
                case 1: SetIce(); break;
                case 2: SetSpazer(); break;
                case 3: SetGravitySuit(); break;
                case 4: SetStickyBall(); break;
                case 5: SetScrewAttack(); break;
                case 6: SetBomb(); break;
                case 7: ChangeJumpForce(); break;
                case 8: SetSpeedBooster(); break;
                case 9: SetSpaceJump(); break;
                case 10: SetPlasma(); break;
                case 11: SetDash(); break;
                case 12: SetHealthySuit(); break;
            }
            buttonEssentials.SetButton(id, selected);
        }
        private void SpaceFirst()
        {
            if (playerItems.ContainsKey(11))
                playerItems[11] = false;

            jumpController.EnableSpace();
            jumpController.DisableDash();
            buttonEssentials.SetButton(11, false);
        }
        private void DashFirst()
        {
            if (playerItems.ContainsKey(9))
                playerItems[9] = false;
            jumpController.EnableDash();
            jumpController.DisableSpace();
            buttonEssentials.SetButton(9, false);
            GameEvents.instance.DashPickedUp();
        }
        public void SetPlasma()
        {
            playerItems[10] = !playerItems[10];

            if (ItemIsSelected(10))
            {
                DisableSpazerAndIce();
                gun.DisableAndSetBeam();
            }
            else
            {
                gun.SetBeam();
            }
        }
        public void SetCharge()
        {
            playerItems[0] = !playerItems[0];
            if (ItemIsSelected(0))
                gun.DisableAndSetBeam();
        }
        public void SetIce()
        {
            playerItems[1] = !playerItems[1];
            if (ItemIsSelected(1))
            {
                DisablePlasma();
                gun.DisableAndSetBeam();
            }
            else
            {
                gun.SetBeam();
            }
        }
        public void SetSpazer()
        {
            playerItems[2] = !playerItems[2];
            if (ItemIsSelected(2))
            {
                gun.DisableAndSetBeam();
                DisablePlasma();
            }
        }
        public void SetBomb()
        {
            playerItems[6] = !playerItems[6];
            gun.SetBombToPool(beams.bomb);
        }
        public void SetDash()
        {
            playerItems[11] = !playerItems[11];
            if (ItemIsSelected(11))
            {
                jumpController.EnableDash();
                jumpController.DisableSpace();
                if (playerItems.ContainsKey(9))
                {
                    buttonEssentials.SetButton(9, false);
                    playerItems[9] = false;
                }
                GameEvents.instance.DashPickedUp();
            }
            else
            {
                jumpController.DisableDash();
            }

        }
        public void SetStickyBall()
        {
            playerItems[4] = !playerItems[4];
            playerController.canStick = !playerController.canStick;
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
        /// 0: charge beam, 1: ice beam, 2: spazer beam, 3: gravity suit, 4: stickyball,
        /// 5: screw attack, 6: bomb,7: high jump, 8: speed booster, 9: space jump, 10: plasma 
        /// 11: dash, 12: healthy suit</summary>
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
            {
                AddItem(element.id, element.selected);
            }
        }
        public void SetGravitySuit()
        {
            playerItems[3] = !playerItems[3];
            if (ItemIsSelected(3))
            {
                skin.SetGravitySuit();
                if (ContainsItem(12))
                {
                    playerItems[12] = false;
                    buttonEssentials.SetButton(12, false);
                }
                playerController.RecoverSpeed();
                PlayerEvents.current.Gravity(true);
            }
        }
        public void SetHealthySuit()
        {
            playerItems[12] = !playerItems[12];
            if (ItemIsSelected(12))
            {
                skin.SetHealthySuit();
                if (ContainsItem(3))
                {
                    playerItems[3] = false;
                    buttonEssentials.SetButton(3, false);
                }
                playerController.RecoverSpeed();
                PlayerEvents.current.Gravity(true);
            }
        }
        public void TrySetPowerSuit()
        {
            if (!ItemIsSelected(3) && !ItemIsSelected(12))
            {
                skin.SetPowerSuit();
                if (ContainsItem(12))
                {
                    playerItems[12] = false;
                    buttonEssentials.SetButton(12, false);
                }
                if (ContainsItem(3))
                {
                    playerItems[3] = false;
                    buttonEssentials.SetButton(3, false);
                }
            }
        }
        public void SetSpaceJump()
        {
            playerItems[9] = !playerItems[9];
            if (ItemIsSelected(9))
            {
                jumpController.EnableSpace();
                jumpController.DisableDash();
                if (playerItems.ContainsKey(11))
                {
                    buttonEssentials.SetButton(11, false);
                    playerItems[11] = false;
                }
            }
            else
                jumpController.DisableSpace();
        }
        public void SetScrewAttack()
        {
            playerItems[5] = !playerItems[5];
            if (ItemIsSelected(5))
                jumpController.EnableScrew();
            else
                jumpController.DisableScrew();
        }

        public void ChangeJumpForce()
        {
            playerItems[7] = !playerItems[7];
            jumpController.ChangeJumpForce(playerItems[7]);
        }
        public void SetSpeedBooster()
        {
            playerItems[8] = !playerItems[8];
            if (ItemIsSelected(8))
                playerRunning.SetSpeedToBooster();
            else
                playerRunning.SetSpeedToDefault();
        }

        #endregion
    }
}