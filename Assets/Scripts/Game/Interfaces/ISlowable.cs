using System.Drawing.Printing;
using UnityEngine;

public interface ISlowable
{
    void ApplySlow(SlowData newSlow);
    void RevokeSlow(SlowData slow);
    int EnemiesOver { get; set; }
}
[System.Serializable]
public class SlowData
{
    public SlowType slowType = SlowType.None;
    [Range(0, 5)]
    [Tooltip("Adds slow force to horizontal speed force.")]
    public float MovementSlow = .1f;
    [Range(0, 1)]
    [Tooltip("Multiplies the rigidbody jump force.")]
    public float JumpForceSlow = 2f;
    public float NewGravityForce = 1f;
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