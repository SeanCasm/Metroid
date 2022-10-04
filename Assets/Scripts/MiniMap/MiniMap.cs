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
        public bool hasItem;
        [Tooltip("Doors to be placed in the tile, must use R: missiles - G: Super missiles - Y: Super bombs. Sort: Top - Right - Bottom - Left")]
        [SerializeField] Color topDoor = Color.black, rightDoor = Color.black;
        [SerializeField] Color bottomDoor = Color.black, leftDoor = Color.black;
        [SerializeField] Tile itemPickedUp, item;
        public bool hasDoor
        {
            get => topDoor != Color.black || rightDoor != Color.black || bottomDoor != Color.black || leftDoor != Color.black;
        }
        public bool explored { get; private set; }
        public bool itemCollected { get; private set; }
        public Tile tile { get; set; }
        public Tile doorTile { get; set; }
        public Vector3Int cellPos => mainTilemap.WorldToCell(transform.position);
        public Tilemap mainTilemap { get; private set; }
        private Tilemap itemTilemap, doorTilemap;
        private void OnEnable()
        {
            GameEvents.instance.onDoorOpened += UpdateDoor;
        }
        private void OnDisable()
        {
            GameEvents.instance.onDoorOpened -= UpdateDoor;
        }
        private void Start()
        {
            mainTilemap = GetComponentInParent<Tilemap>();

            Vector3Int m = Vector3Int.FloorToInt(transform.position / 2.56f);

            tile = mainTilemap.GetTile<Tile>(new Vector3Int(m.x, m.y));

            // if (itemArea)
            //     SetItem(false);
        }
        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player"))
            {
                if (hasDoor) CreateDoor();
                GameEvents.instance.MapUpdate(this);
                explored = true;
            }
        }
        public void UpdateDoor(Vector3 pos)
        {
            Vector3Int m = Vector3Int.FloorToInt(pos / 2.56f);
            if (cellPos == m)
            {
                CreateDoor();
                mainTilemap.SetTile(cellPos, tile);
            }
        }
        public void CreateDoor()
        {
            doorTilemap = mainTilemap.transform.parent.gameObject.GetChild(0).GetComponent<Tilemap>();
            Texture2D doorTex = new Texture2D(8, 8);
            doorTex.filterMode = FilterMode.Point;
            doorTex.wrapMode = TextureWrapMode.Clamp;
            doorTex.mipMapBias = 0;
            Sprite sprite = Sprite.Create(doorTex, new Rect(0, 0, 8, 8), Vector2.one / 2, 8);
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    doorTex.SetPixel(x, y, new Color(0, 0, 0, 0));
                }
            }
            if (topDoor != Color.black)
            {
                doorTex.SetPixel(3, 7, topDoor);
                doorTex.SetPixel(4, 7, topDoor);
            }
            if (rightDoor != Color.black)
            {
                doorTex.SetPixel(7, 3, rightDoor);
                doorTex.SetPixel(7, 4, rightDoor);
            }
            if (bottomDoor != Color.black)
            {
                doorTex.SetPixel(3, 0, bottomDoor);
                doorTex.SetPixel(4, 0, bottomDoor);
            }
            if (leftDoor != Color.black)
            {
                doorTex.SetPixel(0, 3, leftDoor);
                doorTex.SetPixel(0, 4, leftDoor);
            }
            doorTex.Apply();
            doorTile = ScriptableObject.CreateInstance<Tile>();
            doorTile.sprite = sprite;
            doorTilemap.SetTile(cellPos, doorTile);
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

    }
}