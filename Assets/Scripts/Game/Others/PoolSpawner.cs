using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Player;
using MetroidDX.Enemies.AI;

public class PoolSpawner : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    PlayerController playerPos;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(Utilities.playerTag))
        {
            playerPos = other.GetComponentInParent<PlayerController>();
            InvokeRepeating(nameof(Activate), 2f, 3f);
        }
    }
    void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag(Utilities.playerTag))
            CancelInvoke(nameof(Activate));
    }
    void Activate()
    {
        var e = Instantiate(enemyPrefab, transform.position, Quaternion.identity, null);
        AvispaIA enemy = e.GetComponent<AvispaIA>();
        Vector2 pos = playerPos.TransformCenter;
        e.transform.eulerAngles = transform.position.x > pos.x ? transform.up * 180 : Vector2.zero;
        enemy.y = pos.y;
    }
}