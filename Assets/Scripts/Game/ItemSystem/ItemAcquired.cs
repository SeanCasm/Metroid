using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Events;
namespace MetroidDX.Game.Scenario.Items
{
    public class ItemAcquired : MonoBehaviour, ICollecteable
    {
        #region Properties
        public string message;
        [SerializeField] int iD;
        [SerializeField] ItemType itemType;

        public int ID => iD;
        public ItemType iType => itemType;
        #endregion
        #region Unity Methods
        private void OnEnable()
        {
            if (name.Contains("("))
                name = name.Split("(")[0];

            bool registered = GameEvents.instance.CheckExistence(iD, false);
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
                CollectorManager.instance.HandlePickupItem(this);
            }
        }
        #endregion
    }
}
public enum ItemType
{
    Special, Gravity, Healthy, Beam
}
