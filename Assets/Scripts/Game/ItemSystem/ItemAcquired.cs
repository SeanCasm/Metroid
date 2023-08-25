using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Events;
namespace MetroidDX.Game.Scenario.Items
{
    public class ItemAcquired : MonoBehaviour, ICollectable
    {
        #region Properties
        public ItemInfo itemInfo;
        public ItemType itemType;

        #endregion
        #region Unity Methods
        private void OnEnable()
        {
            bool registered = CollectorManager.instance.CheckRegisterItems(itemInfo.id, false);
            if (registered)
            {
                GameEvents.instance.ItemPickUp(transform.position);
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
                CollectorManager.instance.HandlePickupItem(this);
            }
        }
        #endregion
    }
}
public enum ItemType
{
    Special, Gravity, Alpha, Beam, Varia
}
