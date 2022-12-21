using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Player.Habilities
{
    public class SpeedBooster : SpeedBoost
    {
        [SerializeField] Shinespark shinespark;
        public void Cancel()
        {
            if (shinespark.SparkState == SparkSate.None)
                CancelTail();
        }
        public new void CancelFade()
        {
            if (shinespark.SparkState == SparkSate.None)
                base.CancelFade();
        }
    }
}

