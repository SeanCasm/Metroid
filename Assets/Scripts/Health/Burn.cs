using UnityEngine;
public class Burn
{
    public readonly int originId;
    public Coroutine BurnCoroutineAssociated { get; set; }
    public readonly BurnType burnType;
    public Burn(int originId, BurnType burnType)
    {
        this.originId = originId;
        this.burnType = burnType;
    }
}
public enum BurnType
{
    Lava, Laser, Another
}