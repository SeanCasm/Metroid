using System;
using UnityEngine;

public class WallAheadChecker : MonoBehaviour
{
    [SerializeField] Collider2D collider2D;
    [Header("Floor config")]
    [SerializeField] LayerMask groundLayer;
    [SerializeField, Range(.01f, .4f)] float wallDistance, wallEdgeOffset;
    public WallInfo Check(Vector2 dir)
    {
        Vector2 boxCastOrigin = new Vector2(
            collider2D.bounds.center.x + collider2D.bounds.extents.x * dir.x
            , collider2D.bounds.center.y
        );

        RaycastHit2D wallHit = Physics2D.BoxCast(
            boxCastOrigin,
            new Vector2(wallDistance, collider2D.bounds.size.y - wallEdgeOffset),
            0f,
            Vector2.right * dir,
            wallDistance,
            groundLayer
        );
#if UNITY_EDITOR

        Vector2 topLeft = boxCastOrigin + new Vector2(0, (collider2D.bounds.size.y - wallEdgeOffset) * 0.5f);
        Vector2 bottomLeft = boxCastOrigin - new Vector2(0, (collider2D.bounds.size.y - wallEdgeOffset) * 0.5f);
        Vector2 topRight = topLeft + new Vector2(wallDistance * dir.x, 0);
        Vector2 bottomRight = bottomLeft + new Vector2(wallDistance * dir.x, 0);

        Debug.DrawRay(topLeft, topRight - topLeft, Color.red);
        Debug.DrawRay(topRight, bottomRight - topRight, Color.red);
        Debug.DrawRay(bottomRight, bottomLeft - bottomRight, Color.red);
        Debug.DrawRay(bottomLeft, topLeft - bottomLeft, Color.red);
#endif
        if (wallHit.collider)
        {
            float angle = Vector2.Angle(Vector2.up, wallHit.normal);
            bool wallInFront = 90 - angle <= .1f;
            return new()
            {
                wallAhead = wallInFront,
                point = wallHit.point
            };
        }
        return new()
        {
            wallAhead = false,
            point = Vector2.zero
        };
    }

}
public struct WallInfo
{
    public bool wallAhead;
    public Vector2 point;
}