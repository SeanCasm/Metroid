using System.Collections;
public interface IBurnable
{
    IEnumerator HitByBurn(int amount, float rate, int originId, float time = 999);
    bool TakeByBurn(int amount, float rate, Burn burnClass, float time = 999);
    void StopBurn(int id);
}
