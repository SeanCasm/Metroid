using System;
using UnityEngine;
namespace MetroidDX.Events
{
    public class PlayerEvents : MonoBehaviour
    {
        public static PlayerEvents current;
        public event Action onPlayerDeathStart;
        public event Action<bool> onSlow,onGravity;
        private void Start()
        {
            current = this;
        }
        public void PlayerDeathStart()
        {
            if (onPlayerDeathStart != null)
                onPlayerDeathStart();
        }
        public void Slow(bool applySlow)
        {
            if (onSlow != null)
                onSlow(applySlow);
        }
        public void Gravity(bool applySlow)
        {
            if (onGravity != null)
                onGravity(applySlow);
        }

    }
}