using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Audio;
using TMPro;
using UnityEngine.UI;
using MetroidDX.Player.Health;
using MetroidDX.Player.Inventory;
using MetroidDX.Player;
using MetroidDX.Player.Gun;
using MetroidDX.GameInput;
using MetroidDX.Events;
using MetroidDX.Game.UI;

namespace MetroidDX.Game.Scenario.Items
{

    public class CollectorManager : MonoBehaviour
    {
        #region Properties
        public static CollectorManager instance;
        [SerializeField] AudioClip reserveAcquired, itemAcquired;
        [SerializeField] Image suitUI;
        [SerializeField] Suit gravity, corrupt;
        [SerializeField] ButtonUtilities buttonEssentials;
        [SerializeField] AudioMixerGroup mixerToMute;
        [SerializeField] HandCannon gun;
        [SerializeField] PlayerHealth playerHealth;
        private SkinSwapper skin;
        private AudioSource audioPlayer;

        #endregion
        #region Public Methods
        private bool CheckRegisterItems(int id, bool isReserve)
        {
            if (isReserve)
                return PlayerScriptsRefs.current.playerInventory.reserveIdentifiers.Contains(id);

            return PlayerScriptsRefs.current.playerInventory.playerItems.ContainsKey(id);
        }
        private void AddToPlayerInventory(ItemAcquired item)
        {
            buttonEssentials.SetButton(item.ID, true);
            PlayerScriptsRefs.current.playerInventory.AddToItems(item.ID, true);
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
                    SetReserve(reserve, 1);
                    break;
                case ReserveType.SuperBomb:
                    SetReserve(reserve, 2);
                    break;
                case ReserveType.EnergyTank:
                    playerHealth.FillHealth();
                    break;
                case ReserveType.StickyBomb:
                    SetReserve(reserve, 3);
                    break;
                case ReserveType.Special:
                    SetSpecialReserve(reserve);
                    break;
            }
            PlayerScriptsRefs.current.playerInventory.reserveIdentifiers.Add(reserve.ID);
            audioPlayer.clip = reserveAcquired;
            audioPlayer.Play();
            Destroy(reserve.gameObject);
        }
        private void SetSpecialReserve(ReserveAcquired reserve)
        {
        }
        private void SetReserve(ReserveAcquired reserve, int id)
        {
            if (!gun.CheckLimitedAmmo(id)) gun.AddNewLimitedAmmo(id, reserve.Amount);
            else gun.AddCapacityTo(id, reserve.Amount);
        }
        private void ItemAcquired(ItemAcquired item)
        {
            if (item.iType == ItemType.Suit)
            {
                suitUI.sprite = gravity.portait;
                skin = PlayerScriptsRefs.current.skinSwapper;
                skin.SetGravitySuit();
            }
            AddToPlayerInventory(item);
            audioPlayer.clip = itemAcquired;
            Destroy(item.gameObject);
            audioPlayer.Play();
        }
        public void HandlePickupItem(ItemAcquired itemS)
        {
            SetPickupMessage($"{itemS.name} picked up");
            ItemAcquired(itemS);
        }
        public void HandlePickupReserve(ReserveAcquired reserveItem)
        {
            SetPickupMessage($"{reserveItem.nameItem} picked up");
            ReserveAcquired(reserveItem);
        }
        private void SetPickupMessage(string msg)
        {
            MessageHandler.instance.SetMessage(msg, 3f);
        }
        #endregion
    }
}
