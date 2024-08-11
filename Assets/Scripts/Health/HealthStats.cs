using UnityEngine;

namespace MetroidDX.Player
{
    [System.Serializable]
    public class HealthStats
    {
        public int HealthRounds { get => TotalEnergyTanks + 1; }
        public int CurrentETanks { get; private set; }
        public int TotalEnergyTanks { get; set; }
        public int MaxHealth { get; private set; }
        public int CurrentHealth { get; private set; }
        public HealthStats(int energyTanks, int currentHealth, int maxHealth)
        {
            TotalEnergyTanks = energyTanks;
            MaxHealth = maxHealth;
            CurrentETanks = energyTanks;
            CurrentHealth = currentHealth;
        }
        public int HugeHit()
        {
            CurrentHealth = 30;
            CurrentETanks = 0;

            return CurrentHealth;
        }
        public int AddEnergyTankCapacity(int energyTanks)
        {
            TotalEnergyTanks += energyTanks;
            int currentHealth = AddHealth(MaxHealth * energyTanks);
            return currentHealth;
        }
        public (int, bool) TakeHealth(int amount)
        {
            bool isDead = false;
            CurrentHealth -= amount;
            if (!HasHealth())
            {
                CurrentHealth = 0;
                isDead = true;
            }
            if (!isDead && CurrentHealth <= 0)
            {
                CurrentHealth = MaxHealth - Mathf.Abs(CurrentHealth);
                CurrentETanks--;
            }

            return (CurrentHealth, isDead);
        }
        public int AddHealth(int amount)
        {
            CurrentHealth += amount;
            if (CurrentHealth + amount >= MaxHealth)
                CurrentHealth = MaxHealth;

            if (HasReachedRoundLimit())
            {
                int healthNext = CurrentHealth + amount - MaxHealth;
                CurrentETanks++;
                CurrentHealth = healthNext;
            }
            return CurrentHealth;
        }
        public int RefillHealth()
        {
            CurrentETanks = TotalEnergyTanks;
            CurrentHealth = MaxHealth;
            return CurrentHealth;
        }
        public bool HasMaxHealth()
        {
            return CurrentHealth * HealthRounds == HealthRounds * MaxHealth;
        }
        public bool HasHealth()
        {
            return CurrentETanks > 0 || (CurrentHealth > 0 && CurrentETanks == 0);
        }
        public bool HasEnergyTank()
        {
            return CurrentETanks > 0;
        }
        public bool HasEnoughtHealthForShineSpark()
        {
            return (CurrentHealth > 20 && CurrentETanks == 0) || CurrentETanks > 0;
        }
        bool HasReachedRoundLimit()
        {
            return CurrentHealth == MaxHealth && (CurrentETanks < TotalEnergyTanks);
        }
    }
}