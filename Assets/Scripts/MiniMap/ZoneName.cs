using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.UI;
using UnityEngine;
namespace MetroidDX.Game.Map
{
    public class ZoneName : MonoBehaviour
    {
        public string zoneName;
        void OnEnable()
        {
            MessageHandler.instance.SetMessage(zoneName, 5f, null, false);
        }
    }
}
