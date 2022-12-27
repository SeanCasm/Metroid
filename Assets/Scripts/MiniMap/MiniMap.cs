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
        public string[] doorPositionAndType = new string[] { };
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
        // public MapTileCreator mapTileCreator { get; private set; }
        private void Start()
        {
            Vector3Int m = Vector3Int.FloorToInt(transform.position / 2.56f);
            if (localTilemap == null)
                localTilemap = GetComponentInParent<Tilemap>();
            tile = localTilemap.GetTile<Tile>(new Vector3Int(m.x, m.y));
            // mapTileCreator = new MapTileCreator(localTilemap, doorPositionAndType, cellPos);
        }
        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player"))
            {
                // if (hasAnyDoor && !explored) mapTileCreator.CreateDoor();

                // if (areaType == AreaType.Item && !itemOrSaveGenerated)
                //     mapTileCreator.CreateItem();
                // if (areaType == AreaType.Save && !itemOrSaveGenerated)
                //     mapTileCreator.CreateSave();

                GameEvents.instance.MapUpdate(this);
                itemOrSaveGenerated = explored = true;
            }
        }
    }
    public enum AreaType
    {
        Default = 0, Item = 1, Save = 2
    }
}