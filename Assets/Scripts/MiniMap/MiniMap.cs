using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
using UnityEngine.Tilemaps;
namespace MetroidDX.Game.Scenario
{
    /// <summary>
    /// This class is attached over tiles on tilemap game map.
    /// </summary>
    public class MiniMap : MonoBehaviour
    {
        [SerializeField] bool itemArea, bossArea;
        [Tooltip("Doors to be placed in the tile, must use R: missiles - G: Super missiles - Y: Super bombs. Sort: Top - Right - Bottom - Left")]
        [SerializeField] string doors;
        [SerializeField] Tile itemPickedUp, item;
        [SerializeField] float exploredColorRGB;
        public bool explored { get; private set; }
        public bool hasItem { get => itemArea; }
        public bool itemCollected { get; private set; }
        public Tile tile { get; set; }
        public Vector3Int cellPos => mainTilemap.WorldToCell(transform.position);
        public Tilemap mainTilemap { get; private set; }
        private Tilemap itemTilemap;
        private void Start()
        {
            mainTilemap = GetComponentInParent<Tilemap>();
            tile = mainTilemap.GetTile(Vector3Int.FloorToInt(transform.position)) as Tile;

            if (itemArea)
                SetItem(false);
        }
        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player"))
            {
                if (!explored)
                    GameEvents.instance.MapUpdate(this);

                SetExploredTile();
            }
        }
        public void SetTile()
        {
            GameEvents.instance.MapUpdate(this);
        }
        private void SetItem(bool pickedup)
        {
            if (pickedup)
            {
                itemTilemap.SetTile(cellPos, itemPickedUp);
                itemCollected = true;
            }
            else
                itemTilemap.SetTile(cellPos, item);
        }
        private void SetExploredTile()
        {
            if (explored)
                return;

            Color[] pixels = tile.sprite.texture.GetPixels();
            foreach (Color c in pixels)
            {
                if (c != Color.white)
                    c.SetColorRGB(exploredColorRGB);
            }
            explored = true;
        }
    }
}