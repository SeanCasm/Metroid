using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
using UnityEngine.Tilemaps;
namespace MetroidDX.Game.Scenario
{
    public class MiniMap : MonoBehaviour
    {
        public bool itemArea, bossArea;
        public Tile mapTile;
        public Tile unexploredTile { get; set; }
        public Vector3Int cellPos { get; set; }
        private void Start()
        {
            int firstCharInt = int.Parse(mapTile.sprite.name[0].ToString());
            string tilePath = mapTile.sprite.name.Split('_')[1];
            unexploredTile = Resources.Load<Tile>($"{firstCharInt + 2}/{tilePath}");
        }
        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player"))
                GameEvents.instance.MapUpdate(this);
        }
        public void SetTile()
        {
            cellPos = References.instance.map.WorldToCell(transform.position);
            GameEvents.instance.MapUpdate(this);
        }
    }
}