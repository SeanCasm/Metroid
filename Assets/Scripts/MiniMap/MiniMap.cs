using System;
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
        public Tile Tile { get; private set; }
        public Vector3Int CellPosition { get; set; }
        public Vector3 WorldPosition => transform.position;
        public List<DoorData> Doors { get; private set; } = new();
        private Collider2D box;
        private bool playerInside;
        private void OnEnable()
        {
            box = GetComponent<Collider2D>();
            ConfigDoorListToSave();
        }
        public void Initialize(Vector3Int position, Tile tile, string areaName)
        {
            this.CellPosition = position;
            this.Tile = tile;
            this.AreaNameString = areaName;
        }
        private void ConfigDoorListToSave()
        {
            if (topDoorConfig != DoorType.None)
                Doors.Add(new("Top", false, topDoorConfig));
            if (rightDoorConfig != DoorType.None)
                Doors.Add(new("Right", false, rightDoorConfig));
            if (bottomDoorConfig != DoorType.None)
                Doors.Add(new("Bottom", false, bottomDoorConfig));
            if (leftDoorConfig != DoorType.None)
                Doors.Add(new("Left", false, leftDoorConfig));
        }
        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag) && !playerInside)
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
            if (other.CompareTag(Utilities.playerTag))
            {
                playerInside = false;
            }
        }

    }

    [Serializable]
    public enum AreaType
    {
        Default, Item, Save, MapStation, RechargeStation, Elevator
    }
    public enum DoorType
    {
        None, Blue, Missile, SuperMissile, SuperBomb, KeycardRed, KeycardPurple
    }
}