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
        public Vector3Int cellPos => localTilemap.WorldToCell(transform.position);
        private Tilemap localTilemap;
        // private static bool playerInside;
        private void Start()
        {
            Vector3Int m = Vector3Int.FloorToInt(transform.position / 2.56f);
            if (localTilemap == null)
                localTilemap = GetComponentInParent<Tilemap>();
            tile = localTilemap.GetTile<Tile>(new Vector3Int(m.x, m.y));
        }
        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player") /*&& !playerInside*/)
            {
                GameEvents.instance.MapUpdate(this);
                // playerInside = 
                explored = true;
            }
            // else if (col.CompareTag("Player") && playerInside)
            // {
            //     StartCoroutine(nameof(WaitForPlayer), col);
            // }
        }
        // IEnumerator WaitForPlayer(Collider2D col)
        // {
        //     while (playerInside)
        //     {
        //         yield return null;
        //     }
        //     OnTriggerEnter2D(col);
        // }
        // private void OnTriggerExit2D(Collider2D other)
        // {
        //     if (other.CompareTag("Player") && playerInside)
        //         playerInside = false;
        // }
    }
    public enum AreaType
    {
        Default = 0, Item = 1, Save = 2
    }
}