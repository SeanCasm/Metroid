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
        public Tile tile { get; set; }
        public Vector3Int cellPos { get; private set; }
        [SerializeField] Tilemap localTilemap;
        private void OnEnable()
        {
            Vector3Int m = Vector3Int.FloorToInt(transform.position / 2.56f);
            tile = localTilemap.GetTile<Tile>(m);
            cellPos = localTilemap.WorldToCell(transform.position);
        }
        public void PrepareForMapStation()
        {
            print(localTilemap);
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
    public enum AreaType
    {
        Default = 0, Item = 1, Save = 2
    }
}