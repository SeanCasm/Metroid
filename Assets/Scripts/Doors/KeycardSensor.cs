using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;

namespace MetroidDX.Game.Interactable
{
    public class KeycardSensor : Sensor
    {
        [SerializeField] ItemInfo keycardItem;
        void OnTriggerEnter2D(Collider2D collision)
        {
            if (bossDoor)
                return;

            bool isPlayer = collision.CompareTag(Utilities.playerTag);
            if (!isPlayer)
                return;
            if (isAlreadyOpened)
                base.OpenDoor();
            else
            {
                bool containsKeycard = collision.GetComponentInParent<PlayerInventory>().ContainsItem(keycardItem.id);
                if (containsKeycard)
                    base.OpenDoor();
            }
        }
    }
}