using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace MetroidDX.Game.Map
{
    public class TileGameMap
    {
        public string tileName { get; private set; }
        public string[] doors { get; private set; }
        public int areaType { get; private set; }
        public bool explored { get; private set; }
        public bool itemGathered { get; set; }
        int posX;
        int posY;

        public TileGameMap(string tileName, int areaType, bool itemGathered, bool explored, Vector3Int pos, string[] doors)
        {
            this.tileName = tileName;
            this.areaType = areaType;
            this.itemGathered = itemGathered;
            this.explored = explored;
            this.posX = pos.x;
            this.posY = pos.y;
            this.doors = doors;

        }
        public bool ComparePosition(Vector3Int pos) => pos.x == posX && pos.y == posY;
        public Vector3Int position => new Vector3Int(posX, posY, 0);
        public (string, int, bool, bool, int, int, string[]) DataToTuple()
        {
            return (tileName, (int)areaType, itemGathered, explored, posX, posY, doors);
        }
    }
}