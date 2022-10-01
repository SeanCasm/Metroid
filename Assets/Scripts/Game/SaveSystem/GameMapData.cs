using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Game.Scenario;
using UnityEngine.AddressableAssets;

namespace MetroidDX.Game.Map
{
    public class GameMapData : MonoBehaviour
    {
        #region Properties
        [SerializeField] Tilemap mainTilemap;
        [SerializeField] Transform playerIcon;
        [SerializeField] Tile[] mapTiles;
        public List<TileGameMap> tiles { get; set; } = new List<TileGameMap>();

        #endregion
        #region Unity Methods

        void OnEnable()
        {
            GameEvents.instance.onMapUpdate += UpdateTile;
        }
        private void OnDisable()
        {
            GameEvents.instance.onMapUpdate -= UpdateTile;
        }
        #endregion
        public void UpdateTile(MiniMap miniMap)
        {
            Vector3 iconLocation = miniMap.cellPos;
            playerIcon.position = new Vector3(iconLocation.x + 1.75f, iconLocation.y + 1.75f, 0f);
            TileRegister(miniMap);
        }
        #region Private Methods
        private void TileRegister(MiniMap miniMap)
        {
            tiles.Add(new TileGameMap(
                GetTileIndex(miniMap.tile.sprite.name),
                miniMap.hasItem,
                miniMap.itemCollected,
                new Vector2Int(miniMap.cellPos.x, miniMap.cellPos.y)
            ));
        }
        void SetUnexploredTile(MiniMap miniMap)
        {

        }
        private void SetTilesToTilemap()
        {
            tiles.ForEach(item =>
            {
                mainTilemap.SetTile(item.position, mapTiles[item.tileIndex]);
            });
        }
        private int GetTileIndex(string tileName) => int.Parse(tileName);
        
        #endregion
        public void LoadMap(GameData data)
        {
            mainTilemap.ClearAllTiles();
            foreach (var item in data.tileInfo)
            {
                tiles.Add(new TileGameMap(
                    item.Item1,
                    item.Item2,
                    item.Item3,
                    new Vector2Int(item.Item4, item.Item5)
                ));
            }
            SetTilesToTilemap();
        }
    }
}