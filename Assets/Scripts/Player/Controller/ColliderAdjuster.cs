
using UnityEngine;

namespace MetroidDX.Player
{
    public class ColliderAdjuster : MonoBehaviour
    {
        [SerializeField] float colliderPositionOffset = .026f;
        [SerializeField] BoxCollider2D edge;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] PlayerPowerState powerState;
        [SerializeField] CapsuleCollider2D capsule;
        void LateUpdate()
        {
            if (powerState.currentPower != PowerState.Shinespark && Time.timeScale > 0)
                CapsulePosition();
        }
        private void CapsulePosition()
        {
            float y = spriteRenderer.bounds.size.y - .02f;
            float spriteCenter = y / 2;
            capsule.transform.localPosition = new(0, spriteCenter + colliderPositionOffset);
            capsule.size = new(.075f, y);
            edge.transform.position = new(capsule.bounds.center.x, capsule.bounds.min.y + edge.size.y / 2);
        }
    }
}
