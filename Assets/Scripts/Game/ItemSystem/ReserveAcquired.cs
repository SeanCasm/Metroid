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
        private BoxCollider2D box;
        public int Amount { get => amount; }
        public string nameItem { get; set; }
        public int id => transform.position.GetHashCode();
        #endregion
        public ReserveType ItemType { get { return reserveType; } }

        #region Unity Methods
        private void Awake()
        {
            box = GetComponent<BoxCollider2D>();
        }
        private void OnEnable()
        {
            nameItem = gameObject.name;
            bool registered = GameEvents.instance.CheckExistence(id, true);
            if (registered) Destroy(gameObject);
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
                CollectorManager.instance.HandlePickupReserve(this);
        }

        #endregion
    }
}
public enum ReserveType { Missile, SuperMissile, SuperBomb, EnergyTank, StickyBomb, Special }