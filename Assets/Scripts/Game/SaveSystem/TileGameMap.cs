using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Tilemaps;

namespace MetroidDX.Game.Map
{
    public class TileGameMap
    {
        public int tileIndex { get; private set; }
        bool hasItem, itemPickedUp;
        int posX;
        int posY;

        public TileGameMap(int tileIndex, bool hasItem, bool itemPickedUp, Vector2Int pos)
        {
            this.tileIndex = tileIndex;
            this.hasItem = hasItem;
            this.itemPickedUp = itemPickedUp;
            this.posX = pos.x;
            this.posY = pos.y;
        }
        public Vector3Int position => new Vector3Int(posX, posY, 0);
        public (int, bool, bool, int, int) DataToTuple()
        {
            return (tileIndex, hasItem, itemPickedUp, posX, posY);
        }
    }
}