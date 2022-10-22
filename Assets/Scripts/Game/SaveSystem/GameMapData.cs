using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using MetroidDX.Data;
using MetroidDX.Events;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace MetroidDX.Game.Map
{
    public class GameMapData : MonoBehaviour
    {
        #region Properties
        [Tooltip("Main tilemap where tiles will be placed")]
        [SerializeField] Tilemap mainTilemap;
        [SerializeField] Transform playerIcon;
        [SerializeField] Tilemap doorTilemap, itemTilemap;
        GameObject currentArea;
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
            Addressables.InstantiateAsync(
                $"Assets/Prefabs/Map/{roomName}.prefab"
            ).Completed += (AsyncOperationHandle<GameObject> obj) =>
            {
                currentArea = obj.Result;
                currentArea.transform.SetParent(gameObject.transform);
                currentArea.transform.localScale = Vector3.one;
                currentArea.SetActive(true);
                currentArea.name = currentArea.name.Split("(")[0];
            };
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
                (int)miniMap.areaType,
                miniMap.itemCollected,
                explored,
                new Vector2Int(miniMap.cellPos.x, miniMap.cellPos.y),
                miniMap.hasAnyDoor ? new string[] { } : miniMap.doorPositionAndType
            ));
            if (miniMap.hasAnyDoor)
                doorTilemap.SetTile(miniMap.cellPos, miniMap.doorTile);

            if (miniMap.areaType == AreaType.Item)
                miniMap.mapTileCreator.CreateItem();
            else
            if (miniMap.areaType == AreaType.Save)
                miniMap.mapTileCreator.CreateSave();

            if (fromTerminal && miniMap.hasAnyDoor)
                miniMap.mapTileCreator.CreateDoor();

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
                if (r == currentArea.name)
                {
                    ChildTileUpdate();
                }
                else
                {
                    Addressables.InstantiateAsync(
                    $"Assets/Prefabs/Map/{r}.prefab"
                    ).Completed -= (AsyncOperationHandle<GameObject> obj) =>
                    {
                        ChildTileUpdate();

                        if (currentArea.name != r)
                            Addressables.Release(obj.Result);
                    };
                }

            }
            void ChildTileUpdate()
            {
                GameObject[] childs = currentArea.GetChilds();

                foreach (GameObject c in childs)
                    UpdateTileFromTerminal(c.GetComponent<MiniMap>());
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
                    new Vector2Int(tile.Item5, tile.Item6),
                    tile.Item7
                ));
            }

            foreach (TileGameMap item in tiles)
            {
                string path = item.explored ? "Map blue" : "Map";
                Addressables.LoadAssetAsync<Tile>(
                    $"Assets/Tilemap/Tile Palettes/{path}/{item.tileName}.asset"
                ).Completed += (AsyncOperationHandle<Tile> obj) =>
                {
                    mainTilemap.SetTile(item.position, obj.Result);

                    if (item.areaType == 1)
                        LoadItemTile(item);
                    else if (item.areaType == 2)
                        LoadSaveTile(item);

                    if (item.doors != null)
                    {
                        MapTileCreator createDoor = new MapTileCreator(mainTilemap, item.doors, item.position);
                        doorTilemap = createDoor.CreateDoor();
                    }

                    Addressables.Release(obj);
                };
            }
        }
        private void LoadSaveTile(TileGameMap item)
        {
            Addressables.LoadAssetAsync<Sprite>(
                 $"Assets/Sprites/Tiles/misc.png[save]"
            ).Completed += (AsyncOperationHandle<Sprite> obj) =>
            {
                Tile tile = ScriptableObject.CreateInstance<Tile>();
                tile.sprite = obj.Result;
                itemTilemap.SetTile(item.position, tile);
            };
        }
        private void LoadItemTile(TileGameMap item)
        {
            string s = item.itemGathered ? "item_2" : "item_1";
            Addressables.LoadAssetAsync<Sprite>(
                $"Assets/Sprites/Tiles/misc.png[{s}]"
            ).Completed += (AsyncOperationHandle<Sprite> obj) =>
            {
                Tile tile = ScriptableObject.CreateInstance<Tile>();
                tile.sprite = obj.Result;
                itemTilemap.SetTile(item.position, tile);
            };
        }
    }
}