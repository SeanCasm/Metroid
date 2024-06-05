using UnityEngine;
using MetroidDX.Player;
using MetroidDX.Events;
using MetroidDX.Game.UI;

namespace MetroidDX.Game.Scenario.Items
{

    public class CollectorManager : MonoBehaviour
    {
        #region Properties
        public static CollectorManager instance;
        [SerializeField] AudioClip reserveAcquired, itemAcquired;
        [SerializeField] ItemManager itemManager;
        [SerializeField] HandCannon gun;
        [SerializeField] PlayerHealth playerHealth;
        [SerializeField] PlayerInventory playerInventory;
        private AudioSource audioPlayer;
        #endregion
        #region Public Methods
        public bool ItemAlreadyCollected(string itemName)
        {
            return itemManager.HasItemCollected(itemName);
        }
        public bool ReserveAlreadyCollected(int positionHash)
        {
            return playerInventory.ContainsReserve(positionHash);
        }
        #endregion
        #region Unity Methods
        private void Start()
        {
            instance = this;
            audioPlayer = GetComponent<AudioSource>();
        }

        #endregion
        #region Private Methods

        private void ReserveAcquired(Reserve reserve)
        {
            itemManager.CollectReserve(reserve.itemInfo.CodeItemName, true, false);

            switch (reserve.ItemType)
            {
                case ReserveType.Ammunition:
                    SetAmmo(reserve);
                    break;
                case ReserveType.Energy:
                    playerHealth.FillHealth(1);
                    break;
                case ReserveType.Special:
                    break;
                case ReserveType.ReserveTank:
                    SetEnergyReserve(reserve);
                    break;
            }
            playerInventory.AddReserve(reserve.PositionHashCode);
            audioPlayer.clip = reserveAcquired;
            audioPlayer.Play();
            Destroy(reserve.gameObject);
        }

        private void SetEnergyReserve(Reserve reserve)
        {
            playerHealth.AddEnergyReserve(reserve.Amount);
        }
        private void SetAmmo(Reserve reserve)
        {
            string itemName = reserve.itemInfo.CodeItemName;
            if (gun.AmmunitionIsLocked(itemName))
                gun.AddNewAmmunition(itemName, reserve.Amount);
            else
                gun.AddCapacityTo(itemName, reserve.Amount);
        }
        private void ItemAcquired(Item item)
        {
            if (item.itemType == ItemType.Gravity)
                GameEvents.instance.SuitPickUp("gravity");
            else if (item.itemType == ItemType.Alpha)
                GameEvents.instance.SuitPickUp("alpha");
            else if (item.itemType == ItemType.Varia)
                GameEvents.instance.SuitPickUp("varia");

            playerInventory.AddItem(item.ItemInformation.CodeItemName, true);
            audioPlayer.clip = itemAcquired;
            Destroy(item.gameObject);
            audioPlayer.Play();
        }
        public void HandlePickupItem(Item itemS)
        {
            SetPickupMessage($"{itemS.ItemInformation.ItemName}", itemS.ItemInformation.Icon);
            ItemAcquired(itemS);
        }
        public void HandlePickupReserve(Reserve reserveItem)
        {
            SetPickupMessage($"{reserveItem.itemInfo.ItemName}", reserveItem.itemInfo.Icon);
            ReserveAcquired(reserveItem);
        }
        private void SetPickupMessage(string msg, Sprite itemSprite)
        {
            MessageHandler.instance.SetMessage(msg, 5.5f, itemSprite);
        }
        #endregion
    }
}
