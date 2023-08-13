using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MetroidDX.Player.Health;
using MetroidDX.Player;
using MetroidDX.Events;
using MetroidDX.Game.UI;

namespace MetroidDX.Game.Scenario.Items
{

    public class CollectorManager : MonoBehaviour
    {
        #region Properties
        public static CollectorManager instance;
        [SerializeField] NotesMenu notesMenu;
        [SerializeField] AudioClip reserveAcquired, itemAcquired;
        [SerializeField] Image suitUI;
        [SerializeField] Suit gravity, alpha, varia;
        [SerializeField] ButtonUtilities buttonEssentials;
        [SerializeField] HandCannon gun;
        [SerializeField] PlayerHealth playerHealth;
        [SerializeField] PlayerInventory playerInventory;
        private AudioSource audioPlayer;
        #endregion
        #region Public Methods
        private bool CheckRegisterItems(int id, bool isReserve)
        {
            if (isReserve)
                return playerInventory.ContainsReserve(id);

            return playerInventory.ContainsItem(id);
        }
        private void AddToPlayerInventory(int id)
        {
            buttonEssentials.SetButton(id, true);
            playerInventory.AddItem(id, true);
        }
        #endregion
        #region Unity Methods
        private void Start()
        {
            instance = this;
            audioPlayer = GetComponent<AudioSource>();
        }
        private void OnEnable()
        {
            GameEvents.instance.onCheckExistence += CheckRegisterItems;
        }
        private void OnDisable()
        {
            GameEvents.instance.onCheckExistence -= CheckRegisterItems;
        }
        #endregion
        #region Private Methods

        private void ReserveAcquired(ReserveAcquired reserve)
        {
            switch (reserve.ItemType)
            {
                case ReserveType.Missile:
                    gun.AddCapacityTo(0, reserve.Amount);
                    break;
                case ReserveType.SuperMissile:
                    SetAmmo(reserve, 1);
                    break;
                case ReserveType.SuperBomb:
                    SetAmmo(reserve, 2);
                    break;
                case ReserveType.EnergyTank:
                    playerHealth.FillHealth(1);
                    break;
                case ReserveType.StickyBomb:
                    SetAmmo(reserve, 3);
                    break;
                case ReserveType.Special:
                    break;
                case ReserveType.ReserveTank:
                    SetEnergyReserve(reserve);
                    break;
                case ReserveType.ReserveMissile:
                    SetAmmoReserve(0, reserve);
                    break;
                case ReserveType.ReserveSuper:
                    SetAmmoReserve(1, reserve);
                    break;
            }
            playerInventory.AddReserve(reserve.id);
            audioPlayer.clip = reserveAcquired;
            audioPlayer.Play();
            Destroy(reserve.gameObject);
        }
        private void SetAmmoReserve(int limitedAmmoId, ReserveAcquired reserve)
        {
            gun.AddReserve(limitedAmmoId, reserve.Amount);
            buttonEssentials.SetButton(reserve.itemInfo.id);
            notesMenu.AddItem(reserve.itemInfo.id);
        }
        private void SetEnergyReserve(ReserveAcquired reserve)
        {
            int id = reserve.itemInfo.id;
            playerHealth.AddEnergyReserve(reserve.Amount);
            buttonEssentials.SetButton(id);
            notesMenu.AddItem(id);
        }
        private void SetAmmo(ReserveAcquired reserve, int id)
        {
            if (!gun.CheckLimitedAmmo(id))
            {
                notesMenu.AddItem(reserve.itemInfo.id);
                gun.AddNewLimitedAmmo(id, reserve.Amount);
            }
            else gun.AddCapacityTo(id, reserve.Amount);
        }
        private void ItemAcquired(ItemAcquired item)
        {
            if (item.itemType == ItemType.Gravity)
            {
                suitUI.sprite = gravity.portait;
                GameEvents.instance.SuitPickUp("gravity");
            }
            else if (item.itemType == ItemType.Alpha)
            {
                suitUI.sprite = alpha.portait;
                GameEvents.instance.SuitPickUp("alpha");
            }
            else if (item.itemType == ItemType.Varia)
            {
                suitUI.sprite = varia.portait;
                GameEvents.instance.SuitPickUp("varia");
            }
            AddToPlayerInventory(item.itemInfo.id);
            audioPlayer.clip = itemAcquired;
            Destroy(item.gameObject);
            audioPlayer.Play();
        }
        public void HandlePickupItem(ItemAcquired itemS)
        {
            SetPickupMessage($"{itemS.itemInfo.itemName}", itemS.itemInfo.icon);
            notesMenu.AddItem(itemS.itemInfo);
            ItemAcquired(itemS);
        }
        public void HandlePickupReserve(ReserveAcquired reserveItem)
        {
            SetPickupMessage($"{reserveItem.itemInfo.itemName}", reserveItem.itemInfo.icon);
            notesMenu.AddItem(reserveItem.itemInfo);
            ReserveAcquired(reserveItem);
        }
        private void SetPickupMessage(string msg, Sprite itemSprite)
        {
            MessageHandler.instance.SetMessage(msg, 5.5f, itemSprite);
        }
        #endregion
    }
}
