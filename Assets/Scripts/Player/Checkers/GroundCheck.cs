using UnityEngine;

namespace MetroidDX.Player
{
    public class GroundCheck
    {
        public Collider2D Collider { get; private set; }
        readonly float wallDistance, wallEdgeOffset, overHeadCheck;
        LayerMask groundLayer;
        public GroundCheck(Collider2D collider, float wallDistance, float wallEdgeOffset, float overHeadCheck)
        {
            this.Collider = collider;
            this.wallDistance = wallDistance;
            this.wallEdgeOffset = wallEdgeOffset;
            this.overHeadCheck = overHeadCheck;
            this.groundLayer = Utilities.GetGroundLayerIndex();
        }
        public bool HasGroundOverHead()
        {
            Vector2 topSide = new(Collider.bounds.center.x, Collider.bounds.max.y + overHeadCheck);

            Vector2 size = new(Collider.bounds.size.x - 0.04f, overHeadCheck);

#if UNITY_EDITOR
            Vector2 topLeft = topSide - new Vector2(size.x / 2f, 0);
            Vector2 topRight = topSide + new Vector2(size.x / 2f, 0);
            Vector2 bottomLeft = topLeft - new Vector2(0, size.y);
            Vector2 bottomRight = topRight - new Vector2(0, size.y);

            Debug.DrawLine(topLeft, topRight, Color.red);
            Debug.DrawLine(topRight, bottomRight, Color.red);
            Debug.DrawLine(bottomRight, bottomLeft, Color.red);
            Debug.DrawLine(bottomLeft, topLeft, Color.red);
#endif

            var hit = Physics2D.BoxCast(
                topSide,
                size,
                0f,
                Vector2.up,
                0f,
                groundLayer
            );
            return hit.collider != null;
        }
        public (bool, Vector2) HasWallInFront(Vector2 direction)
        {
            Vector2 boxCastOrigin = new(
                Collider.bounds.center.x + Collider.bounds.extents.x * direction.x
                , Collider.bounds.center.y
            );

            RaycastHit2D wallHit = Physics2D.BoxCast(
                boxCastOrigin,
                new Vector2(wallDistance, Collider.bounds.size.y - wallEdgeOffset),
                0f,
                direction,
                wallDistance,
                groundLayer
            );
#if UNITY_EDITOR

            Vector2 topLeft = boxCastOrigin + new Vector2(0, (Collider.bounds.size.y - wallEdgeOffset) * 0.5f);
            Vector2 bottomLeft = boxCastOrigin - new Vector2(0, (Collider.bounds.size.y - wallEdgeOffset) * 0.5f);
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
                return (90 - angle <= .1f, wallHit.normal);
            }
            return (false, wallHit.normal);
        }
        public bool CheckWallInFront(Vector2 direction)
        {
            Vector2 boxCastOrigin = new(
                Collider.bounds.center.x + Collider.bounds.extents.x * direction.x
                , Collider.bounds.center.y
            );

            RaycastHit2D wallHit = Physics2D.BoxCast(
                boxCastOrigin,
                new Vector2(wallDistance, Collider.bounds.size.y - wallEdgeOffset),
                0f,
                direction,
                wallDistance,
                groundLayer
            );
#if UNITY_EDITOR

            Vector2 topLeft = boxCastOrigin + new Vector2(0, (Collider.bounds.size.y - wallEdgeOffset) * 0.5f);
            Vector2 bottomLeft = boxCastOrigin - new Vector2(0, (Collider.bounds.size.y - wallEdgeOffset) * 0.5f);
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
            float centerX = Collider.bounds.center.x;
            float minY = Collider.bounds.min.y;
            return new(centerX, minY);
        }
    }
}