using System;
using UnityEngine;

namespace MetroidDX.Enemies
{
    [Serializable]
    public struct DropProbs
    {
        [SerializeField, Range(0, 1)]
        public float missilePrb, superPrb, bombPrb, stickyPrb, healthPrb, bigHealthPrb, refull;
    }
}