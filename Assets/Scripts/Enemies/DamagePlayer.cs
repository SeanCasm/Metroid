using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Interactable
{
    public class DamagePlayer : MonoBehaviour
    {
        [SerializeField] protected int damage;
        [SerializeField, Range(0f, 1f)] protected float stunProb;
        protected virtual void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                PlayerKnockBack playerKnockBack = collision.GetComponent<PlayerKnockBack>();
                playerKnockBack.TryHitPlayer(damage, transform.position.x, stunProb);
            }
        }
    }
}
