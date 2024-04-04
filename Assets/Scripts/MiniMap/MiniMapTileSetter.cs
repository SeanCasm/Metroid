using UnityEngine;
using UnityEngine.Tilemaps;

namespace MetroidDX.Game.Map
{
    public class MiniMapTileSetter : MonoBehaviour
    {
        [SerializeField] AreaName areaName = AreaName.Monktus;
        private Tilemap tilemap;
        public MiniMap[] minimap { get; private set; }
        private void OnEnable()
        {
            tilemap = GetComponent<Tilemap>();
            minimap = GetComponentsInChildren<MiniMap>();
            foreach (var item in minimap)
            {
                Vector3Int position = tilemap.WorldToCell(item.transform.position);
                item.cellPosition = position;
                item.tile = tilemap.GetTile<Tile>(position);
                item.AreaNameString = areaName.ToString();
            }
        }
    }
    public enum AreaName
    {
        Monktus, Nepture, Caes, Caestida, Atertida, Timurestida
    }
}