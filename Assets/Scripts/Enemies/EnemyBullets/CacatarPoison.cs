using System.Collections;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class CacatarPoison : MonoBehaviour
    {
        [Header("Damage settings")]
        [SerializeField] float rate = 1.25f;
        [SerializeField] float timePoisoned = 3;
        [SerializeField] int poison = 2;
        public void OnPlayerCollision(Collider2D coll)
        {
            transform.SetParent(null);
            IBurnable playerHealth = coll.GetComponentInParent<PlayerHealth>();
            playerHealth.TakeByBurn(poison, rate, timePoisoned);
            Destroy(gameObject);
        }
    }
}