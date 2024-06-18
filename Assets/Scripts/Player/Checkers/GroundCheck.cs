using System.Collections;
using UnityEngine;
using System;

namespace MetroidDX.Player
{
    public class GroundCheck
    {
        CapsuleCollider2D capsule;
        float wallDistance, wallEdgeOffset;
        LayerMask groundLayer;
        public GroundCheck(CapsuleCollider2D capsule, float wallDistance, float wallEdgeOffset, LayerMask groundLayer)
        {
            this.capsule = capsule;
            this.wallDistance = wallDistance;
            this.wallEdgeOffset = wallEdgeOffset;
            this.groundLayer = groundLayer;
        }

        public bool CheckWallInFront(Vector2 direction)
        {
            Vector2 boxCastOrigin = new(
                capsule.bounds.center.x + capsule.bounds.extents.x * direction.x
                , capsule.bounds.center.y
            );

            RaycastHit2D wallHit = Physics2D.BoxCast(
                boxCastOrigin,
                new Vector2(wallDistance, capsule.bounds.size.y - wallEdgeOffset),
                0f,
                direction,
                wallDistance,
                groundLayer
            );
#if UNITY_EDITOR

            Vector2 topLeft = boxCastOrigin + new Vector2(0, (capsule.bounds.size.y - wallEdgeOffset) * 0.5f);
            Vector2 bottomLeft = boxCastOrigin - new Vector2(0, (capsule.bounds.size.y - wallEdgeOffset) * 0.5f);
            Vector2 topRight = topLeft + new Vector2(wallDistance * direction.x, 0);
            Vector2 bottomRight = bottomLeft + new Vector2(wallDistance * direction.x, 0);

            Debug.DrawRay(topLeft, topRight - topLeft, Color.red);
            Debug.DrawRay(topRight, bottomRight - topRight, Color.red);
            Debug.DrawRay(bottomRight, bottomLeft - bottomRight, Color.red);
            Debug.DrawRay(bottomLeft, topLeft - bottomLeft, Color.red);
#endif
            if (wallHit.collider)
            {
                float angle = Vector2.Angle(Vector2.up, wallHit.normal);
                return 90 - angle <= .1f;
            }
            return false;
        }
        public Vector2 GetHurtboxMid()
        {
            float centerX = capsule.bounds.center.x;
            float minY = capsule.bounds.min.y + .016f;
            return new(centerX, minY);
        }
    }
}