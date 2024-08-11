public interface ISlowable
{
    void ApplySlow(SlowData newSlow);
    void RevokeSlow(SlowData slow);
    float FallingSpeedLimiter { get; set; }
}
[System.Serializable]
public class SlowData
{
    public SlowType slowType = SlowType.None;
    public bool IsLiquidSlowType => slowType == SlowType.Liquid;
    public void ApplySlow(ISlowable[] components)
    {
        if (components == null)
            return;
        if (components.Length == 0)
            return;
        for (int i = 0; i < components.Length; i++)
            components[i]?.ApplySlow(this);
    }
    public void RevokeSlow(ISlowable[] components)
    {
        if (components == null)
            return;
        if (components.Length == 0)
            return;
        for (int i = 0; i < components.Length; i++)
            components[i]?.RevokeSlow(this);
    }
}
public enum SlowType
{
    None, Enemy, Liquid, Laser
}