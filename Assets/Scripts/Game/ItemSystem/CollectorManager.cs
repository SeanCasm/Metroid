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
            string itemName = reserve.ItemInformation.CodeItemName;
            switch (reserve.ItemType)
            {
                case ReserveType.Ammunition:

                    int amount = reserve.Amount;
                    gun.AmmunnitionPickupHandler(itemName, amount);
                    break;
                case ReserveType.Energy:
                    itemManager.CollectReserve(itemName, true, false);
                    playerHealth.FillHealth(1);
                    break;
                case ReserveType.Special:
                    break;
                case ReserveType.ReserveTank:
                    itemManager.CollectReserve(itemName, true, false);
                    playerHealth.AddEnergyReserve(reserve.Amount);
                    break;
            }
            playerInventory.AddReserve(reserve.PositionHashCode);
            PlayAudio(reserveAcquired);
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
            PlayAudio(itemAcquired);
        }
        public void HandlePickupItem(Collectable itemS)
        {
            MessageHandler.instance.SetMessage(itemS.ItemInformation, 5.5f);
            if (itemS is Item)
                ItemAcquired(itemS as Item);
            else
                ReserveAcquired(itemS as Reserve);

        }
        private void PlayAudio(AudioClip clip)
        {
            audioPlayer.clip = clip;
            audioPlayer.Play();
        }
        #endregion
    }
}
