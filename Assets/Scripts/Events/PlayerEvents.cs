using System;
using UnityEngine;
namespace MetroidDX.Events
{
    public class PlayerEvents : MonoBehaviour
    {
        public static PlayerEvents current;
        public event Action OnPlayerDeathStart, OnResetController, OnVulnerable;
        public event Func<bool> OnDownflash;
        public event Action OnCrystalFlash;
        public event Func<bool> OnHealthFlash;
        private void Start()
        {
            current = this;
        }
        public void Vulnerable()
        {
            OnVulnerable?.Invoke();
        }
        public bool Downflash()
        {
            if (OnDownflash != null)
                return OnDownflash();
            return false;
        }
        public bool HealthFlash()
        {
            if (OnHealthFlash != null)
                return OnHealthFlash();
            return false;
        }
        public void CrystalFlash()
        {
            OnCrystalFlash?.Invoke();
        }
        public void PlayerDeathStart()
        {
            OnPlayerDeathStart?.Invoke();
        }
        public void ResetController()
        {
            OnResetController?.Invoke();
        }
    }
}