using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
namespace MetroidDX.Game.Scenario.Items
{
    public class ReserveAcquired : MonoBehaviour, ICollecteable
    {
        #region Properties
        [SerializeField] ReserveType reserveType;
        [SerializeField] int amount;
        public int Amount { get => amount; }
        public string nameItem { get; private set; }
        public int id => transform.position.GetHashCode();
        #endregion
        public ReserveType ItemType => reserveType;

        #region Unity Methods
        private void OnEnable()
        {
            nameItem = name.Split("(")[0];
            bool registered = GameEvents.instance.CheckExistence(id, true);
            if (registered)
            {
                if (GetComponentInParent<ItemHider>() != null)
                    Destroy(transform.parent.gameObject);
                else
                    Destroy(gameObject);
            }
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player") && enabled)
            {
                GameEvents.instance.ItemPickUp(transform.position);
                CollectorManager.instance.HandlePickupReserve(this);
            }
        }

        #endregion
    }
}
public enum ReserveType { Missile, SuperMissile, SuperBomb, EnergyTank, StickyBomb, Special }