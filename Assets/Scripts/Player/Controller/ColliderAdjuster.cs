
using UnityEngine;

namespace MetroidDX.Player
{
    public class ColliderAdjuster : MonoBehaviour
    {
        [SerializeField] float colliderPositionOffset = .026f;
        [SerializeField] float colliderClampedSizeOnCrouch;
        [SerializeField] float colliderClampedSizeOnStand;
        [SerializeField] float colliderClampedSizeOnMorph;
        [SerializeField] BoxCollider2D edge;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] PlayerPowerState powerState;
        [SerializeField] CapsuleCollider2D capsule;
        [SerializeField] PlayerController playerController;
        [SerializeField] Transform bubbleParticles;
        void LateUpdate()
        {
            if (powerState.currentPower != PowerState.Shinespark && powerState.currentPower != PowerState.ScrewAttack)
                CapsulePosition();
        }
        private void CapsulePosition()
        {
            float y = spriteRenderer.bounds.size.y - .02f;
            float colliderHeight = y;
            float groundStateClampedY = GetGroundStateClampedYSize();

            if (y > groundStateClampedY)
                colliderHeight = groundStateClampedY;

            capsule.transform.localPosition = transform.up * (colliderHeight + colliderPositionOffset) / 2 + transform.up * .016f;
            capsule.size = new(.075f, colliderHeight);
            bubbleParticles.position = GetBubbleParticlesPosition(capsule);
            edge.transform.position = new(capsule.bounds.center.x, capsule.bounds.min.y + edge.size.y / 2);
        }
        Vector2 GetBubbleParticlesPosition(Collider2D collider)
        {
            float xPosition = collider.bounds.center.x + (.045f * Mathf.Sign(collider.attachedRigidbody.transform.rotation.y));
            float yPosition = collider.bounds.max.y - .04f;
            return playerController.GroundState switch
            {
                GroundState.Stand => new Vector2(xPosition, yPosition),
                GroundState.Crouched => new Vector2(xPosition, yPosition),
                GroundState.Morphball => collider.bounds.center,
                _ => collider.bounds.center,
            };
        }
        float GetGroundStateClampedYSize()
        {
            return playerController.GroundState switch
            {
                GroundState.Stand => colliderClampedSizeOnStand,
                GroundState.Crouched => colliderClampedSizeOnCrouch,
                GroundState.Morphball => colliderClampedSizeOnMorph,
                _ => colliderClampedSizeOnStand,
            };
        }
    }
}