using System;
using UnityEngine;
namespace MetroidDX.Events
{
    public class PlayerEvents : MonoBehaviour
    {
        public static PlayerEvents current;
        public event Action OnPlayerDeathStart, OnVulnerable;
        public event Action<string> OnItemSwapSelection;
        public event Func<bool> OnKeyDown;
        public event Action OnCrystalFlash;
        public event Action<bool> OnFreezed;
        public event Func<bool> OnHealthFlash;
        public event Action<bool> OnVariaSelected;
        public event Action<bool, ISlowable[]> OnGravitySelected;
        private void Awake()
        {
            if (current == null)
            {
                current = this;
                DontDestroyOnLoad(this);
            }
            else
            {
                Destroy(current.gameObject);
                current = this;
                DontDestroyOnLoad(this);
            }
        }
        public void Vulnerable()
        {
            OnVulnerable?.Invoke();
        }
        public void ItemSwapSelection(string itemName)
        {
            OnItemSwapSelection?.Invoke(itemName);
        }
        public void VariaSelected(bool isSelected)
        {
            OnVariaSelected?.Invoke(isSelected);
        }
        public void GravitySelected(bool selected, ISlowable[] slowable)
        {
            OnGravitySelected?.Invoke(selected, slowable);
        }
        public bool Downflash()
        {
            if (OnKeyDown != null)
                return OnKeyDown();
            return false;
        }
        public void Freezed(bool freeze)
        {
            OnFreezed?.Invoke(freeze);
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
    }
}