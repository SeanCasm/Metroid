using MetroidDX.Enemies.AI;
using MetroidDX.Player.Weapon;
using UnityEngine;


public class KraidMask : MonoBehaviour
{
    [SerializeField] KraidAI kraidAI;
    int hitsCount = 3;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Weapon playerWeapon) && hitsCount > 0)
        {
            hitsCount -= (playerWeapon.weaponTier + 1);
            if (hitsCount <= 0)
            {
                hitsCount = 0;
                kraidAI.Roar();
                Invoke(nameof(RestoreHits), 4);
            }
        }
    }
    void RestoreHits()
    {
        hitsCount = 3;
    }
}