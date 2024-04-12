using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace MetroidDX.Game.Map
{
    public class MiniMap : MonoBehaviour
    {
        [SerializeField] DoorType topDoorConfig;
        [SerializeField] DoorType rightDoorConfig;
        [SerializeField] DoorType bottomDoorConfig;
        [SerializeField] DoorType leftDoorConfig;
        public AreaType areaType = AreaType.Default;
        public string AreaNameString { get; set; }
        public bool HasAnyDoor
        {
            get => topDoorConfig != DoorType.None
             || rightDoorConfig != DoorType.None
             || bottomDoorConfig != DoorType.None
             || leftDoorConfig != DoorType.None
            ;
        }
        public bool Explored { get; private set; }
        public bool ItemCollected { get; private set; }
        public Tile Tile { get; set; }
        public Vector3Int CellPosition { get; set; }
        public List<(string side, DoorType doorType)> Doors { get; private set; } = new();
        private Collider2D box;
        private bool playerInside;
        private void OnEnable()
        {
            box = GetComponent<Collider2D>();
            ConfigDoorListToSave();
        }
        private void ConfigDoorListToSave()
        {
            if (topDoorConfig != DoorType.None)
                Doors.Add(("Top", topDoorConfig));
            if (rightDoorConfig != DoorType.None)
                Doors.Add(("Right", rightDoorConfig));
            if (bottomDoorConfig != DoorType.None)
                Doors.Add(("Bottom", bottomDoorConfig));
            if (leftDoorConfig != DoorType.None)
                Doors.Add(("Left", leftDoorConfig));
        }
        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.CompareTag("Player") && !playerInside)
                if (other.bounds.min.x > box.bounds.min.x &&
                    other.bounds.max.x < box.bounds.max.x &&
                    other.bounds.min.y > box.bounds.min.y &&
                    other.bounds.max.y < box.bounds.max.y)
                {
                    GameEvents.instance.MapUpdate(this);
                    Explored = true;
                    playerInside = true;
                }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerInside = false;
            }
        }

    }


    public enum AreaType
    {
        Default = 0, Item = 1, Save = 2, MapStation, RechargeStation, Elevator
    }
    public enum DoorType
    {
        None, Blue, Missile, SuperMissile, SuperBomb, KeycardRed, KeycardPurple
    }
}