using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Tilemaps;

namespace MetroidDX.Game.Map
{
    public class TileGameMap
    {
        public string tileName { get; private set; }
        bool hasItem, itemPickedUp;
        public bool explored { get; private set; }
        int posX;
        int posY;

        public TileGameMap(string tileName, bool hasItem, bool itemPickedUp, bool explored, Vector2Int pos)
        {
            this.tileName = tileName;
            this.hasItem = hasItem;
            this.itemPickedUp = itemPickedUp;
            this.explored = explored;
            this.posX = pos.x;
            this.posY = pos.y;
        }
        public Vector3Int position => new Vector3Int(posX, posY, 0);
        public (string, bool, bool, bool, int, int) DataToTuple()
        {
            return (tileName, hasItem, itemPickedUp, explored, posX, posY);
        }
    }
}