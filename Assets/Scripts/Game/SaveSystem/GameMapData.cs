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
            Addressables.InstantiateAsync(room.mapPath)
            .Completed += (AsyncOperationHandle<GameObject> obj) =>
            {
                Destroy(currentArea);
                currentArea = obj.Result;
                currentArea.transform.SetParent(transform, false);
                currentArea.transform.localScale = new(.16f * Utilities.sectionWidth, .16f * Utilities.sectionHeight);
                currentArea.name = currentArea.name.Split("(")[0];
                currentArea.SetActive(true);
            };
        }
        public void UpdateTile(MiniMap miniMap)
        {
            playerIcon.position = mainTilemap.CellToWorld(miniMap.cellPos) + (Vector3.one * 1.5f);

            TileGameMap c = tiles.FirstOrDefault(item => item.ComparePosition(miniMap.cellPos));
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
        private void UpdateTileFromTerminal(MiniMap miniMap)
        {
            if (!miniMap.explored)
                TileRegister(miniMap, true);
        }

        #region Private Methods
        private void UpdateTileRegistered(MiniMap miniMap)
        {
            TileGameMap prevTile = tiles.Find((TileGameMap item) => item.position == miniMap.cellPos);
            prevTile.HasItemGathered = true;
        }
        private void TileRegister(MiniMap miniMap, bool fromTerminal = false, bool explored = false)
        {
            tiles.Add(new TileGameMap(
                miniMap.tile.sprite.name,
                (int)miniMap.areaType,
                miniMap.itemCollected,
                explored,
                new Vector3Int(miniMap.cellPos.x, miniMap.cellPos.y),
                miniMap.Doors
            ));
            MapTileCreator mapTileCreator = new(mainTilemap, miniMap.Doors, miniMap.cellPos);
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

            if ((fromTerminal && miniMap.HasAnyDoor) || (!fromTerminal && !miniMap.explored && miniMap.HasAnyDoor))
                mapTileCreator.CreateDoor();

            string path = fromTerminal ? "Map" : "Map blue";
            Addressables.LoadAssetAsync<Tile>(
                $"Assets/Tilemap/Tile Palettes/{path}/{miniMap.tile.sprite.name}.asset"
            ).Completed += OnCompleted;

            void OnCompleted(AsyncOperationHandle<Tile> obj)
            {
                Tile tile = fromTerminal ? miniMap.tile : obj.Result;
                mainTilemap.SetTile(miniMap.cellPos, tile);
                playerIcon.position = mainTilemap.CellToWorld(miniMap.cellPos) + (Vector3.one * 1.5f);
                Addressables.Release(obj);
            }
        }
        private void UpdateItem(Vector3 pos)
        {
            Vector3Int m = Utilities.TiledPosition(pos);
            TileGameMap t = tiles.Find(item => item.position == m);

            if (t != null)
            {
                TileBase tile = mainTilemap.GetTile(m);
                MapTileCreator mapTileCreator = new MapTileCreator(mainTilemap, t.Doors, t.position);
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
        void UpdateMapFromTerminal(List<string> rooms)
        {
            StartCoroutine(nameof(LoadAssets), rooms);
        }
        IEnumerator LoadAssets(List<string> rooms)
        {
            loadHandle = Addressables.LoadAssetsAsync<GameObject>(rooms, Callback, Addressables.MergeMode.Intersection);
            yield return loadHandle;
            Addressables.Release(loadHandle);

            void Callback(GameObject obj)
            {
                if (obj.name != currentArea.name)
                    StartCoroutine(nameof(LoadMapTileWithDelay), obj);
                else
                    StartCoroutine(nameof(LoadMapTileWithDelay), currentArea);
            }
        }
        IEnumerator LoadMapTileWithDelay(GameObject obj)
        {
            GameObject t = Instantiate(obj, transform.position, Quaternion.identity, transform);
            yield return t;
            MiniMap[] minimaps = t.GetComponentsInChildren<MiniMap>();
            yield return minimaps;
            foreach (MiniMap m in minimaps)
            {
                if (!tiles.Exists(item => item.position == m.cellPos))
                    UpdateTileFromTerminal(m);
            }
            Destroy(t);
        }
        #endregion
        public void LoadMap(PersistentData data)
        {
            var tileInfo = data.tileInfo;
            Vector2 spawn = new(data.position[0], data.position[1]);
            Vector3Int m = mainTilemap.WorldToCell(spawn);
            // playerIcon.position = new Vector2(m.x + .5f * 3.2f, m.y + .5f * 2.4f);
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