using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;

namespace MetroidDX.Scriptables
{
    [CreateAssetMenu(fileName = "new BaseData", menuName = "ScriptableObjects/Player/BaseData")]
    /// <summary>
    /// Handles the default data for a new game.
    /// </summary>
    public class BaseData : ScriptableObject
    {
        [Header("Player inventory initial ammunition")]
        [Range(0, 50)]
        public int missiles;
        [Range(0, 50)]
        public int superMissiles, powerBombs, stickyBombs;
        [Header("Player health")]
        public int health = 99;
        public int energyTanks;

        [SerializeField] ItemInfo[] startingItems;

        public bool ContainsMissiles() => missiles > 0;
        public bool ContainsSupers() => superMissiles > 0;
        public bool ContainsPowerBombs() => powerBombs > 0;
        public bool ContainsStickyBombs() => stickyBombs > 0;
        public ItemInfo[] GetInventoryDefaultData()
        {
            return startingItems;
        }
    }
}