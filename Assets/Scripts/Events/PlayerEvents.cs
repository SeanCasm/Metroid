using System;
using UnityEngine;
namespace MetroidDX.Events
{
    public class PlayerEvents : MonoBehaviour
    {
        public static PlayerEvents current;
        public event Action onPlayerDeathStart, onResetController,onDashStart,onDashCompleteLoad;
        public event Action<bool> onSlow, onGravity;
        private void Start()
        {
            current = this;
        }
        public void DashStart()
        {
            if (onDashStart != null)
                onDashStart();
        }
        public void DashCompletedLoad()
        {
            if (onDashCompleteLoad != null)
                onDashCompleteLoad();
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
        public void ResetController()
        {
            if (onResetController != null)
                onResetController();
        }
    }
}