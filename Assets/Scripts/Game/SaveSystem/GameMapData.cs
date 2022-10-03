using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Game.Scenario;

namespace MetroidDX.Game.Map
{
    public class GameMapData : MonoBehaviour
    {
        #region Properties
        [Tooltip("Main tilemap where tiles will be placed")]
        [SerializeField] Tilemap mainTilemap;
        [SerializeField] Tilemap[] gameMaps;
        [SerializeField] Tile[] blueTiles;
        [SerializeField] Transform playerIcon;
        [SerializeField] Color explored;
        public List<TileGameMap> tiles { get; set; } = new List<TileGameMap>();
        #endregion
        #region Unity Methods

        void OnEnable()
        {
            GameEvents.instance.onMapUpdate += UpdateTile;
            GameEvents.instance.onRoomChange += EnableCurrentRoomTilemap;
            GameEvents.instance.onMapTerminalStarted += UpdateMapFromTerminal;
        }
        private void OnDisable()
        {
            GameEvents.instance.onMapUpdate -= UpdateTile;
            GameEvents.instance.onRoomChange -= EnableCurrentRoomTilemap;
            GameEvents.instance.onMapTerminalStarted -= UpdateMapFromTerminal;
        }
        #endregion
        public void EnableCurrentRoomTilemap(string roomName)
        {
            foreach (Tilemap map in gameMaps)
            {
                if (map.gameObject.name == roomName)
                {
                    map.gameObject.SetActive(true);
                    break;
                }
            }
        }
        public void UpdateTile(MiniMap miniMap)
        {
            playerIcon.position = miniMap.transform.position;
            
            if (!miniMap.explored)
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
            mainTilemap.SetTile(miniMap.cellPos, blueTiles[int.Parse(miniMap.tile.sprite.name)]);
        }
        
        void UpdateMapFromTerminal(string[] rooms)
        {
            foreach (string r in rooms)
            {
                foreach (Tilemap map in gameMaps)
                {
                    if (r == map.name)
                    {
                        map.gameObject.SetActive(true);
                        GameObject[] childs = map.gameObject.GetChilds();

                        foreach (GameObject c in childs)
                            UpdateTile(c.GetComponent<MiniMap>());
                        map.gameObject.SetActive(false);
                    }
                }
            }
        }
        private int GetTileIndex(string tileName) => int.Parse(tileName);

        #endregion
        public void LoadMap(GameData data)
        {
            EnableCurrentRoomTilemap(data.actualSector);
            foreach (var item in data.tileInfo)
            {
                tiles.Add(new TileGameMap(
                    item.Item1,
                    item.Item2,
                    item.Item3,
                    new Vector2Int(item.Item4, item.Item5)
                ));
            }
            tiles.ForEach(item =>
            {
                mainTilemap.SetTile(item.position, blueTiles[item.tileIndex]);
            });
        }
    }
}