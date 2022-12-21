using System;
using UnityEngine;
namespace MetroidDX.Events
{
    public class PlayerEvents : MonoBehaviour
    {
        public static PlayerEvents current;
        public event Action onPlayerDeathStart, onResetController, onDashStart, onDashCompleteLoad, onVulnerable;
        public event Action<bool> onSlow, onGravity;
        public event Func<bool> onDownflash;
        public event Action onCrystalFlash;
        public event Func<bool> onHealthFlash;
        private void Start()
        {
            current = this;
        }
        public void Vulnerable()
        {
            if (onVulnerable != null)
                onVulnerable();
        }
        public bool Downflash()
        {
            if (onDownflash != null)
                return onDownflash();
            return false;
        }
        public bool HealthFlash()
        {
            if (onHealthFlash != null)
                return onHealthFlash();
            return false;
        }
        public void CrystalFlash()
        {
            if (onCrystalFlash != null)
                onCrystalFlash();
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