using System.Collections;
using MetroidDX.Player;

public interface IBurnable
{
    void ApplyBurnEffect(BurnEffect burnEffect, PlayerHealth playerHealth);
    void RemoveBurnEffect(BurnEffect burnEffect);
    IEnumerator BurnPlayer(BurnEffect burnEffect, PlayerHealth playerHealth);
}
