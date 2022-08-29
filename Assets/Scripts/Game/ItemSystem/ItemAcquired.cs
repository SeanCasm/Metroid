using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Events;
namespace MetroidDX.Game.Scenario.Items
{
    public class ItemAcquired : MonoBehaviour, ICollecteable
    {
        #region Properties
        [SerializeField] string message;
        [SerializeField] int iD;
        [SerializeField] ItemType itemType;
        private BoxCollider2D box;

        public int ID { get { return iD; } }
        public string Message { get { return message; } }
        public ItemType iType { get { return itemType; } }
        #endregion
        #region Unity Methods
        private void OnEnable()
        {
            bool registered = GameEvents.instance.CheckExistence(iD, false);
            if (registered) Destroy(gameObject);
        }
        private void Awake()
        {
            box = GetComponent<BoxCollider2D>();
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                CollectorManager.instance.HandlePickupItem(this);
                if(itemType==ItemType.Suit)
                    gameObject.GetChild(0).transform.SetParent(null);
            }
        }
        #endregion
    }
}
public enum ItemType { Special, Suit, Beam }
