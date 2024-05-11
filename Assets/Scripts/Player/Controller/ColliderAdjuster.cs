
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
        void LateUpdate()
        {
            if (powerState.currentPower != PowerState.Shinespark)
                CapsulePosition();
        }
        private void CapsulePosition()
        {
            float y = spriteRenderer.bounds.size.y - .02f;
            float finalYSize = y;
            float groundStateClampedY = GetGroundStateClampedYSize();

            if (y > groundStateClampedY)
                finalYSize = groundStateClampedY;

            capsule.transform.localPosition = transform.up * (finalYSize + colliderPositionOffset) / 2 + transform.up * .016f;
            capsule.size = new(.075f, finalYSize);
            edge.transform.position = new(capsule.bounds.center.x, capsule.bounds.min.y + edge.size.y / 2);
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
