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
        [SerializeField] Tilemap itemTilemap;
        GameObject currentArea;
        Transform pointerCurrentParent;
        Vector3Int currentCellPosition = Vector3Int.one * 999;
        AsyncOperationHandle<IList<GameObject>> loadHandle;
        public List<TileGameMap> tiles { get; set; } = new List<TileGameMap>();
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
            };
        }
        public void UpdateTile(MiniMap miniMap)
        {
            Vector3Int cellPosition = miniMap.cellPosition;
            if (currentCellPosition == cellPosition)
                return;

            ConfigPlayerIcon(miniMap.transform);
            currentCellPosition = cellPosition;
            TileGameMap c = tiles.FirstOrDefault(item => item.ComparePosition(cellPosition));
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
        #region Private Methods
        public void ConfigPlayerIcon(Transform newParent)
        {
            playerIcon.SetParent(newParent);
            playerIcon.localScale = Vector2.one * 7;
            playerIcon.localPosition = Vector2.zero;
        }
        public void ConfigPlayerIconOnMapMenu()
        {
            pointerCurrentParent = playerIcon.parent;
            ConfigPlayerIcon(null);
            playerIcon.localScale = new(playerIcon.localScale.x * 3.2f, playerIcon.localScale.x * 2.4f);
            Vector3 newPosition = mainTilemap.GetCellCenterWorld(currentCellPosition);
            playerIcon.position = newPosition;
        }
        public void ConfigPlayerIconOnMapMenuOut()
        {
            ConfigPlayerIcon(pointerCurrentParent);
        }
        private void UpdateTileRegistered(MiniMap miniMap)
        {
            TileGameMap prevTile = tiles.Find((TileGameMap item) => item.position == miniMap.cellPosition);
            prevTile.HasItemGathered = true;
        }
        private void TileRegister(MiniMap miniMap, bool fromTerminal = false, bool explored = false)
        {
            tiles.Add(new TileGameMap(
                miniMap.tile.sprite.name,
                (int)miniMap.areaType,
                miniMap.itemCollected,
                explored,
                miniMap.cellPosition,
                miniMap.Doors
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
            print(miniMap.HasAnyDoor);
            if (miniMap.HasAnyDoor)
                mapTileCreator.CreateDoor();

            string path = fromTerminal ? "Map" : "Map blue";
            Addressables.LoadAssetAsync<Tile>(
                $"Assets/Tilemap/Tile Palettes/{path}/{miniMap.tile.sprite.name}.asset"
            ).Completed += OnCompleted;

            void OnCompleted(AsyncOperationHandle<Tile> obj)
            {
                Tile tile = fromTerminal ? miniMap.tile : obj.Result;
                mainTilemap.SetTile(miniMap.cellPosition, tile);
                Addressables.Release(obj);
            }
        }
        private void UpdateItem(Vector3 pos)
        {
            Vector3Int m = itemTilemap.WorldToCell(pos);
            TileGameMap t = tiles.Find(item => item.position == m);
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
            Vector3Int m = Utilities.TiledPosition(pos);
            TileGameMap t = tiles.Find(item => item.position == m);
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
                if (!tiles.Exists(item => item.position == m.cellPosition))
                {
                    if (!m.explored)
                        TileRegister(m, true);
                }
            }
            Destroy(mapInstantiated);
        }

        #endregion
        public void LoadMap(PersistentData data)
        {
            var tileInfo = data.tileInfo;
            for (int i = 0; i < tileInfo.Count; i++)
            {
                tiles.Add(new TileGameMap(
                    tileInfo[i].Item1,
                    tileInfo[i].Item2,
                    tileInfo[i].Item3,
                    tileInfo[i].Item4,
                    new Vector3Int(tileInfo[i].Item5, tileInfo[i].Item6),
                    tileInfo[i].Item7
                ));
                TileGameMap item = tiles[i];
                string path = item.IsExplored ? "Map blue" : "Map";
                Addressables.LoadAssetAsync<Tile>(
                    $"Assets/Tilemap/Tile Palettes/{path}/{item.TileName}.asset"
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