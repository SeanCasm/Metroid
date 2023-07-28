using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player.Health;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class CacatarPoison : Weapon
    {
        [Header("Damage settings")]
        [SerializeField] float rate = 1.25f;
        [SerializeField] int poison = 2, rounds = 4;

        private new void OnTriggerEnter2D(Collider2D other)
        {
            base.OnTriggerEnter2D(other);
            if (other.CompareTag("Player"))
            {
                PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
                playerHealth.ConstantDamage(new RepeatedDamage(poison, rounds, rate));
            }
        }

    }
}
