using System.Collections;
using System.Collections.Generic;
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
                FishIA fish;
                collision.TryGetComponent<FishIA>(out fish);
                fish?.BackToSpawn();
            }
        }
    }
}
