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
            {
                CancelGhost();
                MaterialFade(false);
            }
        }
        public void CancelGhost()
        {
            if (isInvoking)
            {
                SetSpeedOnce(false);
                isInvoking = false;
                StopCoroutine("Ghost");
            }
        }

    }
}

