using UnityEngine;
using MetroidDX.Player;

public class PoolSpawner : MonoBehaviour
{
    [SerializeField] PoolEnemies enemiesPool;
    [SerializeField] int enemiesPerInvoke = 1;
    [SerializeField] float enemiesApearenceRate = 0;
    [SerializeField] float spawnRate = 2;
    PlayerController playerPos;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(Utilities.playerTag))
        {
            playerPos = other.GetComponentInParent<PlayerController>();
            InvokeRepeating(nameof(Activate), spawnRate, spawnRate);
        }
    }
    void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag(Utilities.playerTag))
            CancelInvoke(nameof(Activate));
    }
    void Activate()
    {
        enemiesPool.EnableNextPoolObject(enemiesPerInvoke, enemiesApearenceRate, playerPos.TransformCenter);
    }
}