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
        /// <summary>
        /// t-r-b-l and color hex
        /// </summary>
        public string[] doorPositionAndType;
        public AreaType areaType = AreaType.Default;
        public bool hasAnyDoor
        {
            get => doorPositionAndType.Length > 0;
        }
        public bool explored { get; private set; }
        public bool itemCollected { get; private set; }
        private bool itemOrSaveGenerated;
        public Tile tile { get; set; }
        public Vector3Int cellPos => localTilemap.WorldToCell(transform.position);
        private Tilemap localTilemap;
        public MapTileCreator mapTileCreator { get; private set; }
        private void OnEnable()
        {
            GameEvents.instance.onDoorOpened += UpdateDoor;
            GameEvents.instance.onItemPickUp += UpdateItem;
        }
        private void OnDisable()
        {
            GameEvents.instance.onDoorOpened -= UpdateDoor;
            GameEvents.instance.onItemPickUp -= UpdateItem;
        }
        private void Start()
        {
            if (localTilemap == null)
                localTilemap = GetComponentInParent<Tilemap>();

            Vector3Int m = Vector3Int.FloorToInt(transform.position / 2.56f);

            tile = localTilemap.GetTile<Tile>(new Vector3Int(m.x, m.y));
            mapTileCreator = new MapTileCreator(localTilemap, doorPositionAndType, cellPos);
        }
        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player"))
            {
                if (hasAnyDoor && !explored) mapTileCreator.CreateDoor();

                if (areaType == AreaType.Item && !itemOrSaveGenerated)
                    mapTileCreator.CreateItem();
                if (areaType == AreaType.Save && !itemOrSaveGenerated)
                    mapTileCreator.CreateSave();

                GameEvents.instance.MapUpdate(this);
                itemOrSaveGenerated = explored = true;
            }
        }
        private void UpdateItem(Vector3 pos)
        {
            Vector3Int m = Vector3Int.FloorToInt(pos / 2.56f);
            if (cellPos == m)
            {
                mapTileCreator.CreateItem(true);
                localTilemap.SetTile(cellPos, tile);
                itemCollected = true;
                GameEvents.instance.MapUpdate(this);
            }
        }
        private void UpdateDoor(Vector3 pos, string tileSide)
        {
            Vector3Int m = Vector3Int.FloorToInt(pos / 2.56f);
            if (cellPos == m)
            {
                mapTileCreator.UpdateDoor(tileSide);
                localTilemap.SetTile(cellPos, tile);
            }
        }
    }
    public enum AreaType
    {
        Default = 0, Item = 1, Save = 2
    }
}