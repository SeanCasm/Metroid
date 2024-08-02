using UnityEngine;
using MetroidDX.Player;
using System.Collections;

public class PoolSpawner : MonoBehaviour
{
    [SerializeField] PoolEnemies enemiesPool;
    [SerializeField] int enemiesPerInvoke = 1;
    [SerializeField] float enemiesApearenceRate = 0;
    [SerializeField] float spawnRate = 2;
    Vector2 target;
    Coroutine spawnCoroutine;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(Utilities.playerTag))
        {
            var playerPos = other.GetComponentInParent<PlayerController>();
            spawnCoroutine = StartCoroutine(Activate(playerPos));
        }
    }
    void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag(Utilities.playerTag))
            StopCoroutine(spawnCoroutine);
    }
    IEnumerator Activate(PlayerController playerPos)
    {
        yield return new WaitForSeconds(.1f);
        target = playerPos.TransformCenter;
        while (true)
        {
            for (int i = 0; i < enemiesPerInvoke; i++)
            {
                enemiesPool.EnableNextPoolObject(target);
                yield return new WaitForSeconds(enemiesApearenceRate);
                target += Vector2.up * .16f;
            }
            yield return new WaitForSeconds(spawnRate);
            target = playerPos.TransformCenter;
        }
    }
}