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
                Tile tile = tilemap.GetTile<Tile>(position);
                string areaNameString = areaName.ToString();
                item.Initialize(position, tile, areaNameString);
            }
        }
    }
    public enum AreaName
    {
        Monktus, Nepture, Caes, Caestida, Atertida, Timurestida
    }
}