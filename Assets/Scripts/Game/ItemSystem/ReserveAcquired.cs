using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
namespace MetroidDX.Game.Scenario.Items
{
    public class ReserveAcquired : MonoBehaviour, ICollectable
    {
        #region Properties
        public ItemInfo itemInfo;
        [SerializeField] ReserveType reserveType;
        [SerializeField] int amount;
        public int Amount { get => amount; }
        public int id => transform.position.GetHashCode();
        #endregion
        public ReserveType ItemType => reserveType;

        #region Unity Methods
        private void OnEnable()
        {
            StartCoroutine(nameof(CheckDelayed));
        }
        private IEnumerator CheckDelayed()
        {
            yield return new WaitUntil(() => Time.timeScale == 1);
            bool registered = CollectorManager.instance.CheckRegisterItems(id, true);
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
public enum ReserveType
{
    Missile,
    SuperMissile,
    SuperBomb,
    EnergyTank,
    StickyBomb,
    Special,
    ReserveTank,
    ReserveMissile,
    ReserveSuper
}