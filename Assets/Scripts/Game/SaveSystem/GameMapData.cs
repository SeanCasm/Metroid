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
        [Tooltip("Main tilemap where tiles will be placed")]
        [SerializeField] Tilemap mainTilemap;
        [SerializeField] Transform playerIcon;
        [SerializeField] Tilemap itemTilemap, areaColorTilemap;
        [SerializeField] Tile unexplored, monktus, nepture, caes, caestida, atertida, timurestida;
        [SerializeField] string mapTilesPath = "Assets/Tilemap/Tile Palettes/Map";
        GameObject currentArea;
        Transform pointerCurrentParent;
        Vector3Int currentCellPosition = Vector3Int.one * 999;
        AsyncOperationHandle<IList<GameObject>> loadHandle;
        string currentAreaName;
        Tile currentAreaColorTile;
        public List<TileGameMap> Tiles { get; set; } = new();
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
            playerIcon.SetParent(null);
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
            Vector3Int cellPosition = miniMap.cellPosition;
            if (currentCellPosition == cellPosition)
                return;

            ConfigPlayerIcon(miniMap.transform);
            currentCellPosition = cellPosition;
            TileGameMap c = Tiles.FirstOrDefault(item => item.ComparePosition(cellPosition));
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
        #region Public Methods
        public void ConfigPlayerIcon(Transform newParent)
        {
            playerIcon.SetParent(newParent);
            playerIcon.localScale = Vector2.one * 7;
            playerIcon.localPosition = Vector2.zero;
        }
        public void ConfigPlayerIconOnMapMenu()
        {
            pointerCurrentParent = playerIcon.parent;
            // playerIcon.localScale = new(playerIcon.localScale.x * 3.2f, playerIcon.localScale.x * 2.4f);
            Vector3 newPosition = mainTilemap.GetCellCenterWorld(currentCellPosition);
            playerIcon.position = newPosition;
        }
        public void ConfigPlayerIconOnMapMenuOut()
        {
            ConfigPlayerIcon(pointerCurrentParent);
        }
        private void UpdateTileRegistered(MiniMap miniMap)
        {
            TileGameMap prevTile = Tiles.Find((TileGameMap item) => item.position == miniMap.cellPosition);
            prevTile.HasItemGathered = true;
        }
        private void TileRegister(MiniMap miniMap, bool fromTerminal = false, bool explored = false)
        {
            if (!areaColorTilemap.HasTile(miniMap.cellPosition))
                areaColorTilemap.SetTile(miniMap.cellPosition, currentAreaColorTile);

            if (miniMap.tile != null)
                Tiles.Add(new TileGameMap(
                    miniMap.tile.sprite.name,
                    (int)miniMap.areaType,
                    miniMap.itemCollected,
                    explored,
                    miniMap.cellPosition,
                    miniMap.Doors,
                    miniMap.AreaNameString
                ));

            MapTileCreator mapTileCreator = new(mainTilemap, miniMap.Doors, miniMap.cellPosition);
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
                mapTileCreator.CreateDoor();


            Addressables.LoadAssetAsync<Tile>(
                $"{mapTilesPath}/Map/{miniMap.tile.sprite.name}.asset"
            ).Completed += OnCompleted;


            void OnCompleted(AsyncOperationHandle<Tile> obj)
            {
                Tile tile = fromTerminal ? miniMap.tile : obj.Result;
                if (tile != null)
                    mainTilemap.SetTile(miniMap.cellPosition, tile);

                Addressables.Release(obj);
            }
        }
        private void UpdateItem(Vector3 pos)
        {
            Vector3Int m = itemTilemap.WorldToCell(pos);
            TileGameMap t = Tiles.Find(item => item.position == m);
            if (t != null)
            {
                TileBase tile = mainTilemap.GetTile(m);
                MapTileCreator mapTileCreator = new(mainTilemap, t.Doors, t.position);
                mapTileCreator.CreateItem(true);
                itemTilemap.SetTile(t.position, tile);
                t.HasItemGathered = true;
            }
        }
        private void UpdateDoor(Vector3 pos, string tileSide)
        {
            Vector3Int m = mainTilemap.WorldToCell(pos);
            TileGameMap t = Tiles.Find(item => item.position == m);
            if (t != null)
            {
                TileBase tile = mainTilemap.GetTile(m);
                MapTileCreator mapTileCreator = new(mainTilemap, t.Doors, t.position);
                mapTileCreator.UpdateDoor(tileSide);
                mainTilemap.SetTile(t.position, tile);
            }
        }
        void UpdateMapFromTerminal(string label)
        {
            StartCoroutine(nameof(LoadAssets), label);
        }
        IEnumerator LoadAssets(string label)
        {
            var keys = new List<string>() { label };
            loadHandle = Addressables.LoadAssetsAsync<GameObject>(keys, Callback, Addressables.MergeMode.Intersection);
            yield return new WaitUntil(() => loadHandle.Status == AsyncOperationStatus.Succeeded);

            Addressables.Release(loadHandle);
        }

        void Callback(GameObject mapPrefab)
        {
            var mapInstantiated = Instantiate(mapPrefab, Vector2.zero, Quaternion.identity, transform);
            var miniMapTileSetter = mapInstantiated.GetComponent<MiniMapTileSetter>().minimap;

            foreach (var m in miniMapTileSetter)
            {
                if (!Tiles.Exists(item => item.position == m.cellPosition))
                {
                    if (!m.explored)
                        TileRegister(m, true);
                }
            }
            Destroy(mapInstantiated);
        }

        #endregion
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
        public void LoadMap(PersistentData data)
        {
            var tileInfo = data.tilesData;
            for (int i = 0; i < tileInfo.Count; i++)
            {
                Tiles.Add(new TileGameMap(
                    tileInfo[i].Item1,
                    tileInfo[i].Item2,
                    tileInfo[i].Item3,
                    tileInfo[i].Item4,
                    new Vector3Int(tileInfo[i].Item5, tileInfo[i].Item6),
                    tileInfo[i].doors,
                    tileInfo[i].areaName
                ));
                TileGameMap item = Tiles[i];
                string folder = item.IsExplored ? tileInfo[i].areaName : "Map";
                Addressables.LoadAssetAsync<Tile>(
                    $"{mapTilesPath}/{folder}/{item.TileName}.asset"
                ).Completed += (AsyncOperationHandle<Tile> obj) =>
                {
                    mainTilemap.SetTile(item.position, obj.Result);
                    if (item.AreaType == 1)
                        LoadItemTile(item);
                    else if (item.AreaType == 2)
                        LoadSaveTile(item);
                    if (item.Doors != null)
                    {
                        MapTileCreator createDoor = new(mainTilemap, item.Doors, item.position);
                        foreach (var s in item.Doors)
                            createDoor.CreateDoor();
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
            string s = item.HasItemGathered ? "item_2" : "item_1";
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