using System;
using UnityEngine;
namespace MetroidDX.Events
{
    public class PlayerEvents : MonoBehaviour
    {
        public static PlayerEvents current;
        public event Action onPlayerDeathStart, onPlayerDeathFinish;
        private void Start()
        {
            current = this;
        }
        public void PlayerDeathStart()
        {
            if (onPlayerDeathStart != null)
            {
                onPlayerDeathStart();
            }
        }
        public void PlayerDeathFinish()
        {
            if (onPlayerDeathFinish != null)
            {
                onPlayerDeathFinish();
            }
        }
    }
}