using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Player;
using MetroidDX.Enemies.IA;

public class PoolSpawner : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    private Queue<GameObject> pool = new();
    PlayerController playerPos;
    private void Start()
    {
        for (int i = 0; i < 8; i++)
        {
            var e = Instantiate(enemyPrefab, transform.position, Quaternion.identity, transform);
            pool.Enqueue(e);
            e.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerPos = other.GetComponentInParent<PlayerController>();
            InvokeRepeating(nameof(Activate), 0, 3f);
        }
    }
    void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
            CancelInvoke(nameof(Activate));
    }
    void Activate()
    {
        AvispaIA enemy = pool.Dequeue().GetComponent<AvispaIA>();
        Vector2 pos = playerPos.TransformCenter;
        enemy.gameObject.transform.localScale = transform.position.x > pos.x ? new Vector2(-1, 1) : new Vector2(1, 1);
        enemy.y = pos.y;
        enemy.gameObject.SetActive(true);
    }
}