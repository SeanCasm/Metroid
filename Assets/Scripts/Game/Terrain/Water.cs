using MetroidDX.Enemies.AI;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class Water : Liquid
    {

        private new void OnTriggerExit2D(Collider2D collision)
        {
            base.OnTriggerExit2D(collision);
            if (collision.CompareTag(Utilities.enemyTag))
            {
                bool hasFishScript = collision
                    .transform.parent
                    .TryGetComponent(out SkulteraAI fish);

                if (hasFishScript)
                    fish.StartBackToSpawn();
            }
        }
    }
}