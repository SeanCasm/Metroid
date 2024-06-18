
[System.Serializable]
public struct BurnEffect
{
    public BurnType type;
    public float duration;
    public float damageRate;
    public int damagePerTick;
}
public enum BurnType
{
    Lava, Laser, Gas, Poison, Drain, Another
}