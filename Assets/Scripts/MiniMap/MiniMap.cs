using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace MetroidDX.Game.Map
{
    public class MiniMap : MonoBehaviour
    {
        [SerializeField] Tilemap localTilemap;
        public DoorConfig topDoorConfig;
        public DoorConfig rightDoorConfig;
        public DoorConfig bottomDoorConfig;
        public DoorConfig leftDoorConfig;
        public AreaType areaType = AreaType.Default;
        public bool HasAnyDoor
        {
            get => topDoorConfig.orientedHere
             || rightDoorConfig.orientedHere
             || bottomDoorConfig.orientedHere
             || leftDoorConfig.orientedHere
            ;
        }
        public bool explored { get; private set; }
        public bool itemCollected { get; private set; }
        public Tile tile { get; set; }
        public Vector3Int cellPos { get; private set; }
        public List<(string side, DoorType doorType)> Doors { get; private set; } = new();
        private Collider2D box;
        private bool playerInside;
        private void OnEnable()
        {
            box = GetComponent<Collider2D>();
            cellPos = Utilities.TiledPosition(transform.position);
            tile = localTilemap.GetTile<Tile>(cellPos);
            ConfigDoorListToSave();
        }
        private void ConfigDoorListToSave()
        {
            if (topDoorConfig.orientedHere)
                Doors.Add(("Top", topDoorConfig.doorType));
            if (rightDoorConfig.orientedHere)
                Doors.Add(("Right", rightDoorConfig.doorType));
            if (bottomDoorConfig.orientedHere)
                Doors.Add(("Bottom", bottomDoorConfig.doorType));
            if (leftDoorConfig.orientedHere)
                Doors.Add(("Left", leftDoorConfig.doorType));
        }
        public void PrepareForMapStation()
        {
            Vector3Int m = Utilities.TiledPosition(transform.position);
            tile = localTilemap.GetTile<Tile>(m);
            cellPos = localTilemap.WorldToCell(transform.position);
        }
        //TODO: rehacer deteccion del player en collider

        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.CompareTag("Player") && !playerInside)
                if (other.bounds.min.x > box.bounds.min.x &&
                    other.bounds.max.x < box.bounds.max.x &&
                    other.bounds.min.y > box.bounds.min.y &&
                    other.bounds.max.y < box.bounds.max.y)
                {
                    tile = localTilemap.GetTile<Tile>(cellPos);
                    GameEvents.instance.MapUpdate(this);
                    explored = true;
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
    [System.Serializable]
    public struct DoorConfig
    {
        public bool orientedHere;
        public DoorType doorType;
        public DoorConfig(bool orientedHere, DoorType doorType)
        {
            this.orientedHere = orientedHere;
            this.doorType = doorType;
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