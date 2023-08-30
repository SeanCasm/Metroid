using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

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

        public TileGameMap(string tileName, int areaType, bool itemGathered, bool explored, Vector3Int pos, List<(string side, DoorType doorType)> doors)
        {
            TileName = tileName;
            AreaType = areaType;
            HasItemGathered = itemGathered;
            IsExplored = explored;
            posX = pos.x;
            posY = pos.y;
            Doors = doors;
        }
        public bool ComparePosition(Vector3Int pos) => pos.x == posX && pos.y == posY;
        public Vector3Int position => new Vector3Int(posX, posY, 0);
        public (string, int, bool, bool, int, int, List<(string side, DoorType doorType)> doors) DataToTuple()
        {
            return (TileName, (int)AreaType, HasItemGathered, IsExplored, posX, posY, Doors);
        }
        private List<(string side, string doorType)> ConvertDoorList()
        {
            List<(string side, string doorType)> doorList = new();
            Doors.ForEach(door =>
            {
                doorList.Add((door.side, door.doorType.ToString()));
            });
            return doorList;
        }
    }
}