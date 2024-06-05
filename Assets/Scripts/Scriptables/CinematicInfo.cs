using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Scriptables
{
    [CreateAssetMenu(fileName = "new CinematicInfo", menuName = "ScriptableObjects/Cinematics")]
    public class CinematicInfo : ScriptableObject
    {
        public int id;
        [Multiline(5)]
        public string message = "Something important here...";

    }
}