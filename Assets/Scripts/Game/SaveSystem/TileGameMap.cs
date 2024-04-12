using UnityEngine;
using System.Collections.Generic;
using System;

namespace MetroidDX.Game.Map
{
    [Serializable]
    public class TileGameMap
    {
        public string TileName { get; private set; }
        public List<(string side, DoorType doorType)> Doors { get; private set; } = new();
        public int AreaType { get; private set; }
        public bool IsExplored { get; private set; }
        public bool HasItemGathered { get; set; }
        readonly int posX;
        readonly int posY;
        public string AreaName { get; set; }

        public TileGameMap(string tileName, int areaType, bool itemGathered, bool explored, Vector3Int pos, List<(string side, DoorType doorType)> doors, string areaName)
        {
            TileName = tileName;
            AreaType = areaType;
            HasItemGathered = itemGathered;
            IsExplored = explored;
            posX = pos.x;
            posY = pos.y;
            Doors = doors;
            AreaName = areaName;
        }
        public bool ComparePosition(Vector3Int pos) => pos.x == posX && pos.y == posY;
        public Vector3Int Position => new(posX, posY, 0);
    }
}