using UnityEngine;
using MetroidDX.Events;
using UnityEngine.Events;
using MetroidDX.Scriptables;
namespace MetroidDX.Game.Scenario.Items
{
    public class Item : MonoBehaviour, ICollectable
    {
        #region Properties
        [SerializeField] UnityEvent ActivateEvent;
        [SerializeField] ItemInfo itemInfo;
        public ItemInfo ItemInformation { get => itemInfo; }
        public ItemType itemType;

        #endregion
        #region Unity Methods
        private void Start()
        {
            bool registered = CollectorManager.instance.ItemAlreadyCollected(itemInfo.CodeItemName);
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
                CollectorManager.instance.HandlePickupItem(this);
                ActivateEvent?.Invoke();
            }
        }
        #endregion
    }
}
public enum ItemType
{
    Special, Gravity, Alpha, Beam, Varia
}
