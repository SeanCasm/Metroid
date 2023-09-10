using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Game.UI;
using UnityEngine.Events;

namespace MetroidDX.Player
{
    public class PlayerInventory : MonoBehaviour, IDataLoader
    {

        #region Properties
        [SerializeField] Beams beams;
        [SerializeField] HandCannon gun;
        [SerializeField] SkinSwapper skin;
        [SerializeField] PlayerController playerController;
        [SerializeField] NotesMenu notesMenu;
        [SerializeField] UnityEvent onSpaceJumpPickedUp;
        [SerializeField] UnityEvent onScrewAttackPickedUp;
        public ButtonUtilities buttonEssentials;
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
        public bool ContainsReserve(int id) => reserveIdentifiers.Contains(id);
        public bool ContainsItem(int id) => playerItems.ContainsKey(id);
        public void AddReserve(int id) => reserveIdentifiers.Add(id);
        public void AddItem(int id, bool selected = true)
        {
            playerItems.Add(id, !selected);
            notesMenu.AddItem(id);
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
                case 12: SetAlphaSuit(); break;
                case 13: SetVariaSuit(); break;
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
            playerController.CanStick = !playerController.CanStick;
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

        public bool ItemIsSelected(int itemID)
        {
            if (playerItems.ContainsKey(itemID))
            {
                bool selected = playerItems[itemID];
                return selected;
            }
            else return false;
        }

        public void LoadInventory(PersistentData data)
        {
            reserveIdentifiers = new List<int>(data.reserves);
            foreach (var element in data.items)
            {
                AddItem(element.Key, element.Value);
            }
        }
        public void SetGravitySuit()
        {
            playerItems[3] = !playerItems[3];
            if (ItemIsSelected(3))
            {
                skin.SetGravitySuit(true);
                playerController.RecoverSpeed();
                buttonEssentials.SetButton(3, true);
            }
            else
            {
                skin.SetGravitySuit(false);
                buttonEssentials.SetButton(3, false);
            }
        }
        public void SetAlphaSuit()
        {
            playerItems[12] = !playerItems[12];
            if (ItemIsSelected(12))
            {
                skin.SetAlphaSuit(true);
                buttonEssentials.SetButton(12, true);
            }
            else
            {
                skin.SetAlphaSuit(false);
                buttonEssentials.SetButton(12, false);
            }
        }
        public void SetVariaSuit()
        {
            playerItems[13] = !playerItems[13];
            if (ItemIsSelected(13))
            {
                skin.SetVariaSuit(true);
                buttonEssentials.SetButton(13, true);
            }
            else
            {
                skin.SetVariaSuit(false);
                buttonEssentials.SetButton(13, false);
            }
        }
        public void SetSpaceJump()
        {
            onSpaceJumpPickedUp?.Invoke();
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
            onScrewAttackPickedUp?.Invoke();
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
                playerController.SetSpeedToBooster();
            else
                playerController.SetSpeedToDefault();
        }

        public void LoadDefaultData(BaseData baseData)
        {
            baseData.SetInventoryData(this);
        }

        #endregion
    }
}