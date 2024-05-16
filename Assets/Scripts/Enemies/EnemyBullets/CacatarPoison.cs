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
            IBurnable playerHealth = coll.GetComponentInParent<PlayerHealth>();
            Burn burn = new(gameObject.GetInstanceID(), BurnType.Another);
            playerHealth.TakeByBurn(poison, rate, burn, timePoisoned);
        }

    }
}