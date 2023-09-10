using MetroidDX.Enemies.IA;
using UnityEngine;
namespace MetroidDX.Game
{
    public class FishSwimLimit : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Enemy"))
            {
                collision.TryGetComponent<FishIA>(out FishIA fish);
                fish?.BackToSpawn();
            }
        }
    }
}
