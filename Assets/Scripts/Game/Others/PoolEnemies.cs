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
    public ISpawnable[] PoolList { get; private set; }
    private void Start()
    {
        PoolList = new ISpawnable[poolSize];
        for (int i = 0; i < poolSize; i++)
        {
            var enemyInstantiated = Instantiate(enemy, spawnPoint.position, Quaternion.identity, transform);
            PoolList[i] = enemyInstantiated.GetComponent<ISpawnable>();
            enemyInstantiated.SetActive(false);
        }
    }
    public void EnableNextPoolObject(Vector2 playerPosition)
    {
        PoolList[actual].Enable(playerPosition, spawnPoint.position);
        actual++;
        if (actual == poolSize) actual = 0;
    }
    private void OnDestroy()
    {
        for (int i = 0; i < PoolList.Length; i++)
            PoolList[i].Destroy();
    }
}
