using System.Collections;
using UnityEngine;
using System;

namespace MetroidDX.Player
{
    public class GroundCheck
    {
        public CapsuleCollider2D Capsule { get; private set; }
        float wallDistance, wallEdgeOffset, overHeadCheck;
        LayerMask groundLayer;
        public GroundCheck(CapsuleCollider2D capsule, float wallDistance, float wallEdgeOffset, float overHeadCheck, LayerMask groundLayer)
        {
            this.Capsule = capsule;
            this.wallDistance = wallDistance;
            this.wallEdgeOffset = wallEdgeOffset;
            this.groundLayer = groundLayer;
            this.overHeadCheck = overHeadCheck;
        }
        public bool HasGroundOverHead()
        {
            Vector2 topSide = new(Capsule.bounds.center.x, Capsule.bounds.max.y + .01f);
            Vector2 size = new(Capsule.size.x - .04f, overHeadCheck);
#if UNITY_EDITOR

            Vector2 topLeft = topSide + new Vector2(-size.x / 2f, 0);
            Vector2 topRight = topSide + new Vector2(size.x / 2f, 0);
            Vector2 bottomLeft = topLeft + new Vector2(0, -size.y);
            Vector2 bottomRight = topRight + new Vector2(0, -size.y);

            Debug.DrawLine(topLeft, topRight, Color.red);
            Debug.DrawLine(topRight, bottomRight, Color.red);
            Debug.DrawLine(bottomRight, bottomLeft, Color.red);
            Debug.DrawLine(bottomLeft, topLeft, Color.red);
#endif
            return Physics2D.BoxCast(topSide
                , size
                , 0
                , Vector2.up
                , 0
                , groundLayer
            );
        }
        public bool CheckWallInFront(Vector2 direction)
        {
            Vector2 boxCastOrigin = new(
                Capsule.bounds.center.x + Capsule.bounds.extents.x * direction.x
                , Capsule.bounds.center.y
            );

            RaycastHit2D wallHit = Physics2D.BoxCast(
                boxCastOrigin,
                new Vector2(wallDistance, Capsule.bounds.size.y - wallEdgeOffset),
                0f,
                direction,
                wallDistance,
                groundLayer
            );
#if UNITY_EDITOR

            Vector2 topLeft = boxCastOrigin + new Vector2(0, (Capsule.bounds.size.y - wallEdgeOffset) * 0.5f);
            Vector2 bottomLeft = boxCastOrigin - new Vector2(0, (Capsule.bounds.size.y - wallEdgeOffset) * 0.5f);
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
            float centerX = Capsule.bounds.center.x;
            float minY = Capsule.bounds.min.y + .016f;
            return new(centerX, minY);
        }
    }
}