public interface ISlowable
{
    float CurrentGravityForce { get; set; }
    void ApplySlow(SlowData newSlow);
    void RevokeSlow(SlowData slow);
}
public class SlowData
{
    public readonly SlowType slowType = SlowType.None;
    public float AppliedSlow { get; set; }
    public bool IsLiquidSlowType => slowType == SlowType.Liquid;
    public SlowData(SlowType slowType, float appliedSlow)
    {
        this.slowType = slowType;
        AppliedSlow = appliedSlow;
    }
}
public enum SlowType
{
    None, Enemy, Liquid
}