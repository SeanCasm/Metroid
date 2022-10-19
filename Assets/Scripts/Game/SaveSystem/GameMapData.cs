using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Game.Scenario;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using System.Linq;

namespace MetroidDX.Game.Map
{
    public class GameMapData : MonoBehaviour
    {
        #region Properties
        [Tooltip("Main tilemap where tiles will be placed")]
        [SerializeField] Tilemap mainTilemap;
        [SerializeField] Tilemap[] gameMaps;
        [SerializeField] Transform playerIcon;
        [SerializeField] Color explored;
        [SerializeField] Tilemap doorTilemap;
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
                TileRegister(miniMap, false, true);
        }
        private void UpdateTileFromTerminal(MiniMap miniMap)
        {
            if (!miniMap.explored)
                TileRegister(miniMap, true);
        }
        #region Private Methods
        private void TileRegister(MiniMap miniMap, bool fromTerminal = false, bool explored = false)
        {
            tiles.Add(new TileGameMap(
                miniMap.tile.sprite.name,
                miniMap.hasItem,
                miniMap.itemCollected,
                explored,
                new Vector2Int(miniMap.cellPos.x, miniMap.cellPos.y)
            ));
            if (miniMap.hasDoor)
                doorTilemap.SetTile(miniMap.cellPos, miniMap.doorTile);

            if (fromTerminal && miniMap.hasDoor)
                miniMap.CreateDoor();

            string path = fromTerminal ? "Map" : "Map blue";
            Addressables.LoadAssetAsync<Tile>(
                $"Assets/Tilemap/Tile Palettes/{path}/{miniMap.tile.sprite.name}.asset"
            ).Completed += OnCompleted;

            void OnCompleted(AsyncOperationHandle<Tile> obj)
            {
                Tile tile = fromTerminal ? miniMap.tile : obj.Result;
                mainTilemap.SetTile(miniMap.cellPos, tile);
                Addressables.Release(obj);
            }
        }

        void UpdateMapFromTerminal(string[] rooms)
        {
            foreach (string r in rooms)
            {
                foreach (Tilemap map in gameMaps)
                {
                    if (r == map.name)
                    {
                        bool actualRoom = false;
                        if (!map.gameObject.activeSelf)
                        {
                            map.gameObject.SetActive(true);
                            actualRoom = true;
                        }

                        GameObject[] childs = map.gameObject.GetChilds();

                        foreach (GameObject c in childs)
                            UpdateTileFromTerminal(c.GetComponent<MiniMap>());

                        if (actualRoom)
                            map.gameObject.SetActive(false);
                    }
                }
            }
        }
        #endregion
        public void LoadMap(GameData data)
        {
            EnableCurrentRoomTilemap(data.actualRoom);
            foreach (var tile in data.tileInfo)
            {
                tiles.Add(new TileGameMap(
                    tile.Item1,
                    tile.Item2,
                    tile.Item3,
                    tile.Item4,
                    new Vector2Int(tile.Item5, tile.Item6)
                ));
            }

            foreach (TileGameMap item in tiles)
            {
                Addressables.LoadAssetAsync<Tile>(
                    $"Assets/Tilemap/Tile Palettes/Map blue/{item.tileName}.asset"
                ).Completed += (AsyncOperationHandle<Tile> obj) =>
                {
                    mainTilemap.SetTile(item.position, obj.Result);
                    Addressables.Release(obj);
                };
            }
        }
    }
}