using MetroidDX.Data;
using MetroidDX.Player;
using MetroidDX.Scriptables;
using UnityEngine;

namespace MetroidDX.Game.Interactable
{
    public class KeycardSensor : Sensor
    {
        [SerializeField] ItemInfo keycardItem;
        private void Start()
        {
            if (bossDoor && !RuntimeData.instance.HasElementDestroyed(Id))
            {
                LockDoor();
                return;
            }
        }
        void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag(Utilities.playerTag))
            {
                bool containsKeycard = collision.GetComponentInParent<PlayerInventory>().ContainsItem(keycardItem.CodeItemName);
                if (containsKeycard)
                    base.OpenDoor();
            }
        }
    }
}