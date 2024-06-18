using MetroidDX.Player;
using UnityEngine;

namespace MetroidDX.Enemies
{
    public class RockRipperAI : RipperAI
    {
        [SerializeField] Collider2D bodyCollider;
        [SerializeField] LayerMask playerLayer;
        PlayerController playerTransform;
        protected new void Update()
        {
            base.Update();
            if (playerTransform != null && !playerTransform.IsMoving)
                playerTransform.SetTransformPosition(transform.position);
        }
        private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.CompareTag(Utilities.playerTag))
            {
                if (other.transform.position.y > bodyCollider.bounds.max.y)
                {
                    bodyCollider.forceSendLayers = playerLayer;
                    playerTransform = other.gameObject.GetComponent<PlayerController>();
                }
                else
                    bodyCollider.forceSendLayers = LayerMask.GetMask("Nothing");
            }
        }
        private void OnCollisionExit2D(Collision2D other)
        {
            if (other.gameObject.CompareTag(Utilities.playerTag))
            {
                playerTransform = null;
            }
        }
    }
}