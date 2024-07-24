using MetroidDX.Player;
using MetroidDX.Scriptables;
using UnityEngine;

namespace MetroidDX.Game.Interactable
{
    public class KeycardSensor : Sensor
    {
        [SerializeField] ItemInfo keycardItem;
        private void OnEnable()
        {
            bool containsKeycard = GameEssentials.current.playerInventory.ContainsItem(keycardItem.CodeItemName);
            if (containsKeycard)
            {
                base.OpenDoor();
            }
        }
        void OnTriggerEnter2D(Collider2D collision)
        {
            if (bossDoor)
                return;

            bool isPlayer = collision.CompareTag(Utilities.playerTag);
            if (!isPlayer)
                return;
            if (isAlreadyOpened)
                base.OpenDoor();
        }
    }
}