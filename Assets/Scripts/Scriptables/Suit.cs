using System;
using UnityEngine;
namespace MetroidDX.Scriptables
{
    [CreateAssetMenu(fileName = "new Suit", menuName = "ScriptableObjects/Player/Suit")]
    public class Suit : ScriptableObject, IComparable<Suit>
    {
        public string suitName = "";
        public bool equipped;
        public Sprite portait;
        public Sprite[] suitLeft, suitRight;
        public Sprite[] deathSprites;
        public int priority;
        [Range(0, 1)]
        public float defense = 0;
        [Range(0, 3)]
        public float invulnerableTime = 2;
        [Range(0, 5)]
        public float reserveFillRate = 2.5f;

        public int CompareTo(Suit suit)
        {
            return priority.CompareTo(suit.priority);
        }
    }
}