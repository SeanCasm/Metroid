using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolEnemies : MonoBehaviour
{
    [Header("General configuration")]
    [SerializeField] GameObject enemy;
    [SerializeField] Transform spawnPoint;
    [SerializeField] int poolSize;
    private int actual = 0;
    public List<ISpawnable> PoolList { get; private set; } = new();
    private void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            var enemyInstantiated = Instantiate(enemy, spawnPoint.position, Quaternion.identity, transform);
            PoolList.Add(enemyInstantiated.GetComponent<ISpawnable>());
            enemyInstantiated.SetActive(false);
        }
    }
    public void EnableNextPoolObject(int total, float rate, Vector2 playerPosition)
    {
        if (total == 0)
            for (int i = 0; i < total; i++)
            {
                PoolList[actual].Enable(playerPosition, spawnPoint.position);
                actual++;
                if (actual == poolSize) actual = 0;
            }
        else
            StartCoroutine(EnableEnemy(total, rate, playerPosition));
    }
    IEnumerator EnableEnemy(int total, float rate, Vector2 playerPosition)
    {
        for (int i = 0; i < total; i++)
        {
            PoolList[actual].Enable(playerPosition, spawnPoint.position);
            actual++;
            if (actual == poolSize) actual = 0;
            yield return new WaitForSeconds(rate);
        }
    }
}
