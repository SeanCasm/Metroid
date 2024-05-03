using MetroidDX.Enemies.AI;
using UnityEngine;
namespace MetroidDX.Game
{
    public class FishSwimLimit : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag(Utilities.enemyTag))
            {
                bool hasFishScript = collision
                    .transform.parent
                    .TryGetComponent(out SkulteraAI fish);

                print(hasFishScript);
                if (hasFishScript)
                    fish.StartBackToSpawn();
            }
        }
    }
}
