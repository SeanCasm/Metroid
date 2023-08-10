using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Interactable
{
    public class DamagePlayer : MonoBehaviour
    {
        [SerializeField] int damage;
        public int Damage { get { return damage; } }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                PlayerKnockBack playerKnockBack = collision.GetComponent<PlayerKnockBack>();
                playerKnockBack.TryHitPlayer(damage, transform.position.x);
            }
        }
    }
}
