using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.Tilemaps;

namespace MetroidDX.Game.Map
{
    public class MapTileCreator
    {
        Tilemap mainTilemap;
        readonly List<(string side, DoorType doorType)> doors = new();
        Vector3Int cellPos;
        bool created;
        readonly Dictionary<DoorType, string> doorColorPalette = new(){
            {DoorType.Blue,"#42ADFF"},
            {DoorType.Missile,"#FF12DA"},
            {DoorType.SuperMissile,"#7AFF00"},
            {DoorType.SuperBomb,"#FF9A00"},
        };
        public MapTileCreator(Tilemap mainTilemap, List<(string side, DoorType doorType)> doors, Vector3Int cellPos)
        {
            this.mainTilemap = mainTilemap;
            this.doors = doors;
            this.cellPos = cellPos;
        }
        public void UpdateDoor(string tileSide = "")
        {
            (Tilemap doorTilemap, Texture2D doorTex) = CreateTile();
            ColorUtility.TryParseHtmlString(doorColorPalette[DoorType.Blue], out Color doorColor);
            for (int i = 0; i < doors.Count; i++)
            {
                string side = doors[i].side.ToString();
                if (side == tileSide)
                {
                    doors[i] = (side, doors[i].doorType);
                    break;
                }
            }
            SetDoorPixels(tileSide, doorTex, doorColor);
            Sprite sprite = Sprite.Create(doorTex, new Rect(0, 0, 8, 8), Vector2.one / 2, 8);
            Tile doorTile = ScriptableObject.CreateInstance<Tile>();
            doorTile.sprite = sprite;
            doorTilemap.SetTile(cellPos, doorTile);
        }
        private void SetDoorPixels(string tileSide, Texture2D doorTex, Color doorColor)
        {
            switch (tileSide)
            {
                case "Top":
                    doorTex.SetPixel(3, 7, doorColor);
                    doorTex.SetPixel(4, 7, doorColor);
                    doorTex.SetPixel(3, 6, doorColor);
                    doorTex.SetPixel(4, 6, doorColor);

                    doorTex.SetPixel(2, 6, Color.white);
                    doorTex.SetPixel(5, 6, Color.white);
                    break;
                case "Right":
                    doorTex.SetPixel(7, 3, doorColor);
                    doorTex.SetPixel(7, 4, doorColor);
                    doorTex.SetPixel(6, 3, doorColor);
                    doorTex.SetPixel(6, 4, doorColor);

                    doorTex.SetPixel(6, 2, Color.white);
                    doorTex.SetPixel(6, 5, Color.white);
                    break;
                case "Bottom":
                    doorTex.SetPixel(3, 0, doorColor);
                    doorTex.SetPixel(4, 0, doorColor);
                    doorTex.SetPixel(3, 1, doorColor);
                    doorTex.SetPixel(4, 1, doorColor);

                    doorTex.SetPixel(2, 1, Color.white);
                    doorTex.SetPixel(5, 1, Color.white);
                    break;
                case "Left":
                    doorTex.SetPixel(0, 3, doorColor);
                    doorTex.SetPixel(0, 4, doorColor);
                    doorTex.SetPixel(1, 3, doorColor);
                    doorTex.SetPixel(1, 4, doorColor);

                    doorTex.SetPixel(1, 2, Color.white);
                    doorTex.SetPixel(1, 5, Color.white);
                    break;
            }
            doorTex.Apply();
        }
        public void CreateDoor(bool fromLoadGame = false)
        {
            if (created)
                return;

            (Tilemap doorTilemap, Texture2D doorTex) = CreateTile();
            Sprite sprite = Sprite.Create(doorTex, new Rect(0, 0, 8, 8), Vector2.one / 2, 8);

            if (doors.Count > 0)
            {
                foreach (var (side, doorType) in doors)
                {
                    string tileSide = side.ToString();
                    string color = doorColorPalette[doorType];

                    ColorUtility.TryParseHtmlString(color, out Color doorColor);
                    SetDoorPixels(tileSide, doorTex, doorColor);
                }
            }

            Tile doorTile = ScriptableObject.CreateInstance<Tile>();
            doorTile.sprite = sprite;
            doorTilemap.SetTile(cellPos, doorTile);
            created = true;
        }
        private (Tilemap, Texture2D) CreateTile()
        {
            Tilemap doorTilemap = mainTilemap.transform.parent.gameObject.GetChild(0).GetComponent<Tilemap>();
            Texture2D doorTex = new Texture2D(8, 8)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                mipMapBias = 0
            };

            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                    doorTex.SetPixel(x, y, new Color(0, 0, 0, 0));

            doorTex.Apply();
            return (doorTilemap, doorTex);
        }
        public void CreateItem(bool pickedup = false)
        {
            Tilemap itemTilemap = mainTilemap.transform.parent.gameObject.GetChild(1).GetComponent<Tilemap>();
            Tile areaTile = ScriptableObject.CreateInstance<Tile>();
            string s = pickedup ? "item_2" : "item_1";
            Addressables.LoadAssetAsync<Sprite>(
                $"Assets/Sprites/Tiles/misc.png[{s}]"
            ).Completed += (AsyncOperationHandle<Sprite> obj) =>
            {
                areaTile.sprite = obj.Result;
                itemTilemap.SetTile(cellPos, areaTile);

                Addressables.Release<Sprite>(obj.Result);
            };
        }
        public void CreateSave()
        {
            Tilemap itemTilemap = mainTilemap.transform.parent.gameObject.GetChild(1).GetComponent<Tilemap>();
            Tile areaTile = ScriptableObject.CreateInstance<Tile>();
            Addressables.LoadAssetAsync<Sprite>(
                "Assets/Sprites/Tiles/misc.png[save]"
            ).Completed += (AsyncOperationHandle<Sprite> obj) =>
            {
                areaTile.sprite = obj.Result;
                itemTilemap.SetTile(cellPos, areaTile);
                Addressables.Release<Sprite>(obj.Result);
            };
        }
    }
}