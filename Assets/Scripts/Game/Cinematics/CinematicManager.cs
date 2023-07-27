using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Cinematics
{
    public class CinematicManager : MonoBehaviour
    {
        public CinematicManager current;
        private void Awake()
        {
            if (!current)
            {
                DontDestroyOnLoad(gameObject);
                current = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
