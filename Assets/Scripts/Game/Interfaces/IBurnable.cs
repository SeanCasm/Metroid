using System.Collections;
public interface IBurnable
{
    IEnumerator HitByBurn(int amount, float rate, float time = 999);
    bool TakeByBurn(int amount, float rate, float time = 999, BurnType burnType = BurnType.Another);
    void StopBurn();
}
public enum BurnType
{
    Lava, Laser, Another
}