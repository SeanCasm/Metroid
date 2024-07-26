using UnityEngine;
using System.Collections.Generic;
using System;

namespace MetroidDX.Game.Map
{
    [Serializable]
    public class TileMapData
    {
        public string AreaColorTileName { get; private set; }
        public string BoundsTileName { get; private set; } = null;
        public List<DoorData> Doors { get; private set; } = new();
        public AreaType AreaType { get; private set; }
        public bool IsExplored { get; set; }
        public bool HasItemGathered { get; set; }
        readonly int posX;
        readonly int posY;
        public string AreaName { get; set; }

        public TileMapData(string areaColorTileName, AreaType areaType, bool explored, Vector3Int pos, List<DoorData> doors, string areaName)
        {
            AreaColorTileName = areaColorTileName;
            AreaType = areaType;
            IsExplored = explored;
            posX = pos.x;
            posY = pos.y;
            Doors = doors;
            AreaName = areaName;

            BoundsTileName = null;
        }
        public TileMapData(string areaColorTileName, string tileName, AreaType areaType, bool explored, Vector3Int pos, List<DoorData> doors, string areaName)
        {
            AreaColorTileName = areaColorTileName;
            BoundsTileName = tileName;
            AreaType = areaType;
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