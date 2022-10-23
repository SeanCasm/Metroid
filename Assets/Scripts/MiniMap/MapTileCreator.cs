using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.Tilemaps;

namespace MetroidDX.Game.Map
{
    public class MapTileCreator
    {
        Tilemap mainTilemap;
        string[] doorColors;
        Vector3Int cellPos;
        bool created;
        public MapTileCreator(Tilemap mainTilemap, string[] doorColors, Vector3Int cellPos)
        {
            this.mainTilemap = mainTilemap;
            this.doorColors = doorColors;
            this.cellPos = cellPos;
        }
        public void UpdateDoor(string tileSide = "")
        {
            (Tilemap doorTilemap, Texture2D doorTex) = CreateTile();
            Color doorColor = new Color(0, 0, 0, 0);
            ColorUtility.TryParseHtmlString("#42ADFF", out doorColor);
            SetTilePixel(tileSide, doorTex, doorColor);
            Sprite sprite = Sprite.Create(doorTex, new Rect(0, 0, 8, 8), Vector2.one / 2, 8);
            Tile doorTile = ScriptableObject.CreateInstance<Tile>();
            doorTile.sprite = sprite;
            doorTilemap.SetTile(cellPos, doorTile);
        }
        private void SetTilePixel(string tileSide, Texture2D doorTex, Color doorColor)
        {
            switch (tileSide)
            {
                case "t":
                    doorTex.SetPixel(3, 7, doorColor);
                    doorTex.SetPixel(4, 7, doorColor);
                    break;
                case "r":
                    doorTex.SetPixel(7, 3, doorColor);
                    doorTex.SetPixel(7, 4, doorColor);
                    break;
                case "b":
                    doorTex.SetPixel(3, 0, doorColor);
                    doorTex.SetPixel(4, 0, doorColor);
                    break;
                case "l":
                    doorTex.SetPixel(0, 3, doorColor);
                    doorTex.SetPixel(0, 4, doorColor);
                    break;
            }
            doorTex.Apply();
        }
        public void CreateDoor()
        {
            if (created)
                return;

            (Tilemap doorTilemap, Texture2D doorTex) = CreateTile();
            Sprite sprite = Sprite.Create(doorTex, new Rect(0, 0, 8, 8), Vector2.one / 2, 8);

            if (doorColors.Length > 0)
            {
                foreach (string d in doorColors)
                {
                    string tileSide = d.Split("-")[0];
                    string color = d.Split("-")[1];

                    Color doorColor = new Color(0, 0, 0, 0);

                    ColorUtility.TryParseHtmlString(color, out doorColor);
                    SetTilePixel(tileSide, doorTex, doorColor);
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
            Texture2D doorTex = new Texture2D(8, 8);
            doorTex.filterMode = FilterMode.Point;
            doorTex.wrapMode = TextureWrapMode.Clamp;
            doorTex.mipMapBias = 0;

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