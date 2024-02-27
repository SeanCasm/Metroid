using UnityEngine;
using UnityEngine.Tilemaps;

namespace MetroidDX.Game.Map
{
    public class MiniMapTileSetter : MonoBehaviour
    {
        private Tilemap tilemap;
        public MiniMap[] minimap { get; private set; }
        private void OnEnable()
        {
            tilemap = GetComponent<Tilemap>();
            minimap = GetComponentsInChildren<MiniMap>(true);
            foreach (var item in minimap)
            {
                Vector3Int position = tilemap.WorldToCell(item.transform.position);
                item.cellPos = position;
                item.tile = tilemap.GetTile<Tile>(position);
            }
        }
    }
}