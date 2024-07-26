using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using MetroidDX.Data;
using MetroidDX.Events;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using MetroidDX.Scriptables;

namespace MetroidDX.Game.Map
{
    public class GameMapData : MonoBehaviour, IDataLoader
    {
        #region Properties
        [Tooltip("Main tilemap where bounds tiles will be placed")]
        [SerializeField] Tilemap mainTilemap;
        [SerializeField] Tilemap itemTilemap, areaColorTilemap;
        [SerializeField] Transform playerIcon;
        [SerializeField] Tile unexplored, monktus, nepture, caes, caestida, atertida, timurestida;
        [SerializeField] Tile[] mapTilesCollection;
        GameObject currentArea;
        Vector3Int currentCellPosition = Vector3Int.one * 999;
        AsyncOperationHandle<IList<GameObject>> loadHandle;
        string currentAreaName;
        Tile currentAreaColorTile;
        public Dictionary<int, TileMapData> BoundariesTiles { get; set; } = new();
        #endregion
        #region Unity Methods

        void OnEnable()
        {
            GameEvents.instance.OnMapUpdate += UpdateTile;
            GameEvents.instance.OnRoomChange += EnableCurrentRoomTilemap;
            GameEvents.instance.OnMapTerminalStarted += UpdateMapFromTerminal;
            GameEvents.instance.OnDoorOpened += UpdateDoor;
            GameEvents.instance.OnItemPickUp += UpdateItem;
        }
        private void OnDisable()
        {
            GameEvents.instance.OnMapUpdate -= UpdateTile;
            GameEvents.instance.OnRoomChange -= EnableCurrentRoomTilemap;
            GameEvents.instance.OnMapTerminalStarted -= UpdateMapFromTerminal;
            GameEvents.instance.OnDoorOpened -= UpdateDoor;
            GameEvents.instance.OnItemPickUp -= UpdateItem;
        }
        #endregion
        public void EnableCurrentRoomTilemap(CurrentZone room)
        {
            Addressables.InstantiateAsync(room.mapPath)
            .Completed += (AsyncOperationHandle<GameObject> obj) =>
            {
                Destroy(currentArea);
                currentArea = obj.Result;
                currentArea.SetActive(false);
                currentArea.transform.SetParent(transform, false);
                currentArea.transform.localScale = new(.16f * Utilities.sectionWidth, .16f * Utilities.sectionHeight);
                currentArea.SetActive(true);
                currentArea.name = currentArea.name.Split("(")[0];

                currentAreaName = room.zoneName;
                currentAreaColorTile = GetTileColor();
            };
        }
        public void UpdateTile(MiniMap miniMap)
        {
            Vector3Int cellPosition = miniMap.CellPosition;
            if (currentCellPosition == cellPosition)
                return;

            currentCellPosition = cellPosition;
            ConfigPlayerIcon();
            TileMapData tileData = GetTileData(currentCellPosition);
            if (tileData == null)
            {
                TileRegister(miniMap);
                return;
            }

            if (!tileData.IsExplored && !tileData.HasItemGathered)
                TileRegister(miniMap);
        }
        private void ConfigPlayerIcon()
        {
            Vector3 newPosition = areaColorTilemap.GetCellCenterWorld(currentCellPosition);
            playerIcon.position = newPosition;
        }
        private void TileRegisterByTerminal(MiniMap miniMap)
        {
            Vector3Int cellPosition = miniMap.CellPosition;
            bool hasTileInPosition = areaColorTilemap.HasTile(cellPosition);
            if (hasTileInPosition)
                return;

            areaColorTilemap.SetTile(cellPosition, unexplored);

            if (miniMap.Tile != null)
                mainTilemap.SetTile(cellPosition, miniMap.Tile);

            int id = CreateIdFromVector3Int(cellPosition);
            CreateTiles(miniMap);
            TileMapData tileData = CreateTileGameMapObjectFromMinimap(miniMap, false);
            BoundariesTiles.Add(id, tileData);
        }
        int CreateIdFromVector3Int(Vector3Int cellPosition)
        {
            return cellPosition.x * 1000 + cellPosition.y;
        }
        private void TileRegister(MiniMap miniMap)
        {
            Vector3Int cellPosition = miniMap.CellPosition;
            int id = CreateIdFromVector3Int(cellPosition);
            TileMapData t = CreateTileGameMapObjectFromMinimap(miniMap, true);
            bool hasTileInPosition = areaColorTilemap.HasTile(cellPosition);
            areaColorTilemap.SetTile(cellPosition, currentAreaColorTile);

            if (!hasTileInPosition)
                BoundariesTiles.Add(id, t);
            else
                BoundariesTiles[id] = t;

            hasTileInPosition = mainTilemap.HasTile(cellPosition);
            if (miniMap.Tile != null && !hasTileInPosition)
            {
                int index = int.Parse(miniMap.Tile.sprite.name);
                Tile wallTileToPaint = mapTilesCollection[index];
                mainTilemap.SetTile(cellPosition, wallTileToPaint);
            }

            CreateTiles(miniMap);
        }
        void CreateTiles(MiniMap miniMap)
        {
            MapTileCreator mapTileCreator = new(mainTilemap, miniMap.Doors, miniMap.CellPosition);
            switch (miniMap.areaType)
            {
                case AreaType.Item:
                    mapTileCreator.CreateItem();
                    break;
                case AreaType.Save:
                    mapTileCreator.CreateSave();
                    break;
                case AreaType.RechargeStation:
                    mapTileCreator.CreateRecharge();
                    break;
                case AreaType.MapStation:
                    mapTileCreator.CreateMapStation();
                    break;
                case AreaType.Elevator:
                    mapTileCreator.CreateElevator();
                    break;
            }
            if (miniMap.HasAnyDoor)
                mapTileCreator.CreateAllDoors();
        }
        TileMapData CreateTileGameMapObjectFromMinimap(MiniMap miniMap, bool explored)
        {
            Vector3Int cellPosition = miniMap.CellPosition;
            string areaColorName = LoadTileColor(miniMap.AreaNameString).sprite.name;
            if (miniMap.Tile != null)
            {
                string tileName = miniMap.Tile.sprite.name;
                return new TileMapData(
                    areaColorName,
                    tileName,
                    miniMap.areaType,
                    explored,
                    cellPosition,
                    miniMap.Doors,
                    miniMap.AreaNameString
                );
            }

            return new TileMapData(
                areaColorName,
                miniMap.areaType,
                explored,
                cellPosition,
                miniMap.Doors,
                miniMap.AreaNameString
            );

        }
        private void UpdateItem()
        {
            TileMapData tileData = GetTileData(currentCellPosition);
            if (tileData != null)
            {
                MapTileCreator mapTileCreator = new(mainTilemap, tileData.Doors, tileData.Position);
                mapTileCreator.CreateItem(true);
                tileData.HasItemGathered = true;
            }
        }
        private void UpdateDoor(Vector3 pos, string tileSide)
        {
            Vector2 currentScale = mainTilemap.transform.localScale;
            mainTilemap.transform.localScale = new Vector3(3.2f, 2.4f, 0);
            Vector3Int m = mainTilemap.WorldToCell(pos);
            TileMapData tileData = FindTileByPosition(m);
            mainTilemap.transform.localScale = currentScale;
            if (tileData != null)
            {
                MapTileCreator mapTileCreator = new(mainTilemap, tileData.Doors, m);
                mapTileCreator.UpdateDoor(tileSide);
            }
        }
        TileMapData FindTileByPosition(Vector3Int position)
        {
            return BoundariesTiles
                    .Values
                    .First(tile => tile.ComparePosition(position));
        }
        TileMapData GetTileData(Vector3Int position)
        {
            int id = CreateIdFromVector3Int(position);
            if (BoundariesTiles.ContainsKey(id))
                return BoundariesTiles[id];
            else
                return null;
        }
        void UpdateMapFromTerminal(string label)
        {
            StartCoroutine(nameof(LoadAssets), label);
        }
        IEnumerator LoadAssets(string label)
        {
            var keys = new List<string>() { label };
            loadHandle = Addressables.LoadAssetsAsync<GameObject>(keys, CallbackFromTerminal, Addressables.MergeMode.Intersection);
            yield return new WaitUntil(() => loadHandle.Status == AsyncOperationStatus.Succeeded);

            Addressables.Release(loadHandle);
        }

        void CallbackFromTerminal(GameObject mapPrefab)
        {
            var mapInstantiated = Instantiate(mapPrefab, Vector2.zero, Quaternion.identity, transform);
            var miniMapTileSetter = mapInstantiated.GetComponent<MiniMapTileSetter>().minimap;

            foreach (var m in miniMapTileSetter)
                TileRegisterByTerminal(m);
            Destroy(mapInstantiated);
        }

        Tile GetTileColor()
        {
            return currentAreaName switch
            {
                Utilities.Monktus => monktus,
                Utilities.Caes => caes,
                Utilities.Caestida => caestida,
                Utilities.Timurestida => timurestida,
                Utilities.Nepture => nepture,
                Utilities.Atertida => atertida,
                _ => monktus,
            };
        }
        Tile LoadTileColor(string areaName)
        {
            return areaName switch
            {
                Utilities.Monktus => monktus,
                Utilities.Caes => caes,
                Utilities.Caestida => caestida,
                Utilities.Timurestida => timurestida,
                Utilities.Nepture => nepture,
                Utilities.Atertida => atertida,
                _ => monktus,
            };
        }
        void LoadAreaTypes(TileMapData item)
        {
            switch (item.AreaType)
            {
                case AreaType.Item:
                    LoadItemTile(item);
                    break;
                case AreaType.Save:
                    LoadAreaTile("save", item);
                    break;
                case AreaType.MapStation:
                    LoadAreaTile("map", item);
                    break;
                case AreaType.Elevator:
                    LoadAreaTile("elevator", item);
                    break;
                case AreaType.RechargeStation:
                    LoadAreaTile("recharge", item);
                    break;
            }
        }
        void LoadDoorTiles(TileMapData tile)
        {
            if (tile.Doors != null && tile.Doors.Count > 0)
            {
                MapTileCreator createDoor = new(mainTilemap, tile.Doors, tile.Position);
                createDoor.CreateAllDoors();
                for (int i = 0; i < tile.Doors.Count; i++)
                {
                    if (tile.Doors[i].IsOpened)
                        createDoor.UpdateDoor(tile.Doors[i].Side);
                }
            }
        }
        void LoadColoredAreaTile(TileMapData item)
        {
            Tile tileColored = item.IsExplored ? LoadTileColor(item.AreaName) : unexplored;
            areaColorTilemap.SetTile(item.Position, tileColored);
        }
        private void LoadAreaTile(string tileName, TileMapData item)
        {
            Addressables.LoadAssetAsync<Sprite>(
                 $"Assets/Sprites/Tiles/misc.png[{tileName}]"
            ).Completed += (AsyncOperationHandle<Sprite> obj) =>
            {
                Tile tile = ScriptableObject.CreateInstance<Tile>();
                tile.sprite = obj.Result;
                itemTilemap.SetTile(item.Position, tile);
            };
        }
        private void LoadItemTile(TileMapData item)
        {
            string s = item.HasItemGathered ? "item_2" : "item_1";
            Addressables.LoadAssetAsync<Sprite>(
                $"Assets/Sprites/Tiles/misc.png[{s}]"
            ).Completed += (AsyncOperationHandle<Sprite> obj) =>
            {
                Tile tile = ScriptableObject.CreateInstance<Tile>();
                tile.sprite = obj.Result;
                itemTilemap.SetTile(item.Position, tile);
            };
        }

        public void LoadDefaultData(BaseData baseData)
        {
        }

        public void LoadFromSaveFileData(PersistentData data)
        {
            var tileInfo = data.tilesData;
            foreach (var item in tileInfo)
            {
                TileMapData tileData = item.Value;
                BoundariesTiles.Add(item.Key, tileData);

                LoadAreaTypes(tileData);
                LoadColoredAreaTile(tileData);
                LoadDoorTiles(tileData);
                if (tileData.BoundsTileName != null)
                {
                    string tileName = tileData.BoundsTileName;
                    Tile tile = mapTilesCollection[int.Parse(tileName)];
                    mainTilemap.SetTile(tileData.Position, tile);
                }
            }
        }
    }
}