using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
        public List<TileMapData> Tiles { get; set; } = new();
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
            TileMapData c = Tiles.FirstOrDefault(item => item.ComparePosition(cellPosition));
            if (c == null)
            {
                TileRegister(miniMap, false, true);
            }
            else
            {
                if (!c.IsExplored && !c.HasItemGathered)
                    TileRegister(miniMap, false, true);
                else if (c.IsExplored && c.HasItemGathered)
                    UpdateTileRegistered(miniMap);
            }
        }
        private void ConfigPlayerIcon()
        {
            Vector3 newPosition = areaColorTilemap.GetCellCenterWorld(currentCellPosition);
            playerIcon.position = newPosition;
        }
        private void UpdateTileRegistered(MiniMap miniMap)
        {
            TileMapData prevTile = Tiles.Find((TileMapData item) => item.Position == miniMap.CellPosition);
            prevTile.HasItemGathered = true;
        }
        private void TileRegister(MiniMap miniMap, bool fromTerminal = false, bool explored = false)
        {
            Vector3Int cellPosition = miniMap.CellPosition;
            if (!miniMap.Explored && fromTerminal)
                areaColorTilemap.SetTile(cellPosition, unexplored);

            if ((!areaColorTilemap.HasTile(cellPosition) || !miniMap.Explored) && !fromTerminal)
                areaColorTilemap.SetTile(cellPosition, currentAreaColorTile);

            if (miniMap.Tile != null)
            {
                TileMapData t = CreateTileGameMapObjectFromMinimap(miniMap, explored);
                Tiles.Add(t);
            }

            MapTileCreator mapTileCreator = new(mainTilemap, miniMap.Doors, cellPosition);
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

            if (miniMap.Tile)
            {
                int index = int.Parse(miniMap.Tile.sprite.name);
                Tile tile = fromTerminal ? miniMap.Tile : mapTilesCollection[index];
                if (tile != null)
                    mainTilemap.SetTile(cellPosition, tile);
            }
        }
        TileMapData CreateTileGameMapObjectFromMinimap(MiniMap miniMap, bool explored)
        {
            Vector3Int cellPosition = miniMap.CellPosition;
            return new TileMapData(
                    miniMap.Tile.sprite.name,
                    (int)miniMap.areaType,
                    miniMap.ItemCollected,
                    explored,
                    cellPosition,
                    miniMap.Doors,
                    miniMap.AreaNameString
                );
        }
        private void UpdateItem()
        {
            Vector3Int m = itemTilemap.WorldToCell(playerIcon.position);
            TileMapData t = Tiles.Find(item => item.Position == m);
            if (t != null)
            {
                MapTileCreator mapTileCreator = new(mainTilemap, t.Doors, t.Position);
                mapTileCreator.CreateItem(true);
                t.HasItemGathered = true;
            }
        }
        private void UpdateDoor(Vector3 pos, string tileSide)
        {
            Vector2 currentScale = mainTilemap.transform.localScale;
            mainTilemap.transform.localScale = new Vector3(3.2f, 2.4f, 0);
            Vector3Int m = mainTilemap.WorldToCell(pos);
            mainTilemap.transform.localScale = currentScale;
            TileMapData t = Tiles.Find(item => item.Position == m);
            if (t != null)
            {
                MapTileCreator mapTileCreator = new(mainTilemap, t.Doors, m);
                mapTileCreator.UpdateDoor(tileSide);
            }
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
            {
                if (!Tiles.Exists(item => item.Position == m.CellPosition))
                {
                    if (!m.Explored)
                        TileRegister(m, true);
                }
            }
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
        public void LoadMap(PersistentData data)
        {
            var tileInfo = data.tilesData;
            for (int i = 0; i < tileInfo.Count; i++)
            {
                Tiles.Add(tileInfo[i]);

                TileMapData item = Tiles[i];

                LoadAreaTypes(item);
                LoadColoredAreaTile(item);
                LoadTilesDoors(item);
                string tileName = tileInfo[i].TileName;

                Tile tile = mapTilesCollection[int.Parse(tileName)];
                mainTilemap.SetTile(item.Position, tile);
            }
        }
        void LoadAreaTypes(TileMapData item)
        {
            if (item.AreaType == 1)
                LoadItemTile(item);
            else if (item.AreaType == 2)
                LoadSaveTile(item);
        }
        void LoadTilesDoors(TileMapData tile)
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
        private void LoadSaveTile(TileMapData item)
        {
            Addressables.LoadAssetAsync<Sprite>(
                 $"Assets/Sprites/Tiles/misc.png[save]"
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
    }
}