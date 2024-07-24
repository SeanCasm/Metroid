namespace MetroidDX.Player
{
    [System.Serializable]
    public class EnergyReserves
    {
        public int TotalEnergyReserves { get; set; }
        public int MaxEnergyReserves { get; set; }
        public EnergyReserves(int energyReservesAmount)
        {
            AddEnergyReservesAmount(energyReservesAmount);
        }
        public void AddEnergyReservesAmount(int amount)
        {
            TotalEnergyReserves += amount;
            MaxEnergyReserves += amount;
        }
        public bool HasMaxEnergyReserves() => TotalEnergyReserves == MaxEnergyReserves;
    }
}