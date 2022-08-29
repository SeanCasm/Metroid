using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Metroid;
namespace MetroidDX.GameInput
{
    public class BaseGameInput : MonoBehaviour
    {
        public static Metroid inputClass;
        private void Awake()
        {
            inputClass = new Metroid();
        }
    }
}
