using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace MetroidDX.Game.Map
{
    /// <summary>
    /// This class is attached over tiles on tilemap game map.
    /// </summary>
    public class MiniMap : MonoBehaviour
    {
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
        [SerializeField] Tilemap localTilemap;
        private void OnEnable()
        {
            Vector3Int m = Vector3Int.FloorToInt(transform.position / 2.56f);
            tile = localTilemap.GetTile<Tile>(m);
            cellPos = localTilemap.WorldToCell(transform.position);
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
            Vector3Int m = Vector3Int.FloorToInt(transform.position / 2.56f);
            tile = localTilemap.GetTile<Tile>(m);
            cellPos = localTilemap.WorldToCell(transform.position);
            Time.timeScale = 0;
        }
        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player"))
            {
                Vector3Int m = Vector3Int.FloorToInt(transform.position / 2.56f);
                tile = localTilemap.GetTile<Tile>(m);
                cellPos = localTilemap.WorldToCell(transform.position);
                GameEvents.instance.MapUpdate(this);
                explored = true;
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