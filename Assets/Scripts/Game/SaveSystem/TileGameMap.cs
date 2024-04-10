using UnityEngine;
using System.Collections.Generic;

namespace MetroidDX.Game.Map
{
    public class TileGameMap
    {
        public string TileName { get; private set; }
        public List<(string side, DoorType doorType)> Doors { get; private set; } = new();
        public int AreaType { get; private set; }
        public bool IsExplored { get; private set; }
        public bool HasItemGathered { get; set; }
        readonly int posX;
        readonly int posY;
        readonly string areaName;

        public TileGameMap(string tileName, int areaType, bool itemGathered, bool explored, Vector3Int pos, List<(string side, DoorType doorType)> doors, string areaName)
        {
            TileName = tileName;
            AreaType = areaType;
            HasItemGathered = itemGathered;
            IsExplored = explored;
            posX = pos.x;
            posY = pos.y;
            Doors = doors;
            this.areaName = areaName;
        }
        public bool ComparePosition(Vector3Int pos) => pos.x == posX && pos.y == posY;
        public Vector3Int position => new Vector3Int(posX, posY, 0);
        public (string, int, bool, bool, int, int, List<(string side, DoorType doorType)> doors, string areaName) DataToTuple()
        {
            return (TileName, (int)AreaType, HasItemGathered, IsExplored, posX, posY, Doors, areaName);
        }
    }
}