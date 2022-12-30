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
            GameEvents.instance.onMapUpdate += UpdateTile;
            GameEvents.instance.onRoomChange += EnableCurrentRoomTilemap;
            GameEvents.instance.onMapTerminalStarted += UpdateMapFromTerminal;
            GameEvents.instance.onDoorOpened += UpdateDoor;
            GameEvents.instance.onItemPickUp += UpdateItem;
        }
        private void OnDisable()
        {
            GameEvents.instance.onMapUpdate -= UpdateTile;
            GameEvents.instance.onRoomChange -= EnableCurrentRoomTilemap;
            GameEvents.instance.onMapTerminalStarted -= UpdateMapFromTerminal;
            GameEvents.instance.onDoorOpened -= UpdateDoor;
            GameEvents.instance.onItemPickUp -= UpdateItem;
        }
        #endregion
        public void EnableCurrentRoomTilemap(string roomName)
        {
            Addressables.InstantiateAsync(
                $"Assets/Prefabs/Map/{roomName}.prefab"
            ).Completed += (AsyncOperationHandle<GameObject> obj) =>
            {
                Destroy(currentArea);
                currentArea = obj.Result;
                currentArea.transform.SetParent(transform);
                currentArea.transform.localScale = Vector3.one;
                currentArea.SetActive(true);
                currentArea.name = currentArea.name.Split("(")[0];
            };
        }
        public void UpdateTile(MiniMap miniMap)
        {
            playerIcon.position = miniMap.transform.position;
            TileGameMap c = tiles.Find(item => item.position == miniMap.cellPos);
            if (c == null)
            {
                if (!miniMap.explored && !miniMap.itemCollected)
                    TileRegister(miniMap, false, true);
                else if (miniMap.explored && miniMap.itemCollected)
                    UpdateTileRegistered(miniMap);

            }
            else
            {
                if (!c.explored && !c.itemGathered)
                    TileRegister(miniMap, false, true);
                else if (c.explored && c.itemGathered)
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
            prevTile.itemGathered = true;
        }
        private void TileRegister(MiniMap miniMap, bool fromTerminal = false, bool explored = false)
        {
            // print($"Tile: {miniMap.tile}");
            // print($"Cellpos: {miniMap.cellPos}");
            // print($"Area: {miniMap.areaType}");
            // print($"Item collected: {miniMap.itemCollected}");
            // print($"Explored area: {miniMap.explored}");
            tiles.Add(new TileGameMap(
                miniMap.tile.sprite.name,
                (int)miniMap.areaType,
                miniMap.itemCollected,
                explored,
                new Vector2Int(miniMap.cellPos.x, miniMap.cellPos.y),
                miniMap.doorPositionAndType
            ));
            MapTileCreator mapTileCreator = new MapTileCreator(mainTilemap, miniMap.doorPositionAndType, miniMap.cellPos);
            if (miniMap.areaType == AreaType.Item)
                mapTileCreator.CreateItem();
            else
            if (miniMap.areaType == AreaType.Save)
                mapTileCreator.CreateSave();

            if ((fromTerminal && miniMap.hasAnyDoor) || (!fromTerminal && !miniMap.explored && miniMap.hasAnyDoor))
                mapTileCreator.CreateDoor();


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
        private void UpdateItem(Vector3 pos)
        {
            Vector3Int m = Vector3Int.FloorToInt(pos / 2.56f);
            TileGameMap t = tiles.Find(item => item.position == m);

            if (t != null)
            {
                TileBase tile = mainTilemap.GetTile(m);
                MapTileCreator mapTileCreator = new MapTileCreator(mainTilemap, t.doors, t.position);
                mapTileCreator.CreateItem(true);
                itemTilemap.SetTile(t.position, tile);
                t.itemGathered = true;
            }
        }
        private void UpdateDoor(Vector3 pos, string tileSide)
        {
            Vector3Int m = Vector3Int.FloorToInt(pos / 2.56f);
            TileGameMap t = tiles.Find(item => item.position == m);
            if (t != null)
            {
                TileBase tile = mainTilemap.GetTile(m);
                MapTileCreator mapTileCreator = new MapTileCreator(mainTilemap, t.doors, t.position);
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
                {
                    foreach (GameObject c in currentArea.GetChilds())
                        UpdateTileFromTerminal(c.GetComponent<MiniMap>());
                }
            }
        }
        IEnumerator LoadMapTileWithDelay(GameObject obj)
        {
            GameObject t = Instantiate(obj, transform.position, Quaternion.identity, transform);
            yield return new WaitForSecondsRealtime(.2f);
            foreach (GameObject c in t.GetChilds())
            {
                MiniMap m = c.GetComponent<MiniMap>();
                if (!tiles.Exists(item => item.position == m.cellPos))
                    UpdateTileFromTerminal(m);
            }
            yield return new WaitForSecondsRealtime(.5f);
            Destroy(t);
        }
        #endregion
        public void LoadMap(GameData data)
        {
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
                        foreach (string s in item.doors)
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