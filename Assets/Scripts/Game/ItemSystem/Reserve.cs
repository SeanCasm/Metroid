using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using MetroidDX.Scriptables;
using UnityEngine;
namespace MetroidDX.Game.Scenario.Items
{
    public class Reserve : MonoBehaviour, ICollectable
    {
        #region Properties
        public ItemInfo itemInfo;
        [SerializeField] ReserveType reserveType;
        [SerializeField] int amount;
        public int Amount { get => amount; }
        public int PositionHashCode => transform.position.GetHashCode();
        #endregion
        public ReserveType ItemType => reserveType;

        #region Unity Methods
        private void Start()
        {
            bool registered = CollectorManager.instance.ReserveAlreadyCollected(PositionHashCode);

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
            if (collision.CompareTag(Utilities.playerTag) && enabled)
            {
                GameEvents.instance.ItemPickUp();
                CollectorManager.instance.HandlePickupReserve(this);
            }
        }

        #endregion
    }
}
public enum ReserveType
{
    Ammunition,
    Energy,
    Special,
    ReserveTank,
}