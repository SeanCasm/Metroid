using MetroidDX.Enemies.AI;
using UnityEngine;
namespace MetroidDX.Game
{
    public class FishSwimLimit : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Enemy"))
            {
                bool hasFishScript = collision.TryGetComponent(out FishIA fish);
                if (hasFishScript)
                    fish.BackToSpawn();
            }
        }
    }
}
