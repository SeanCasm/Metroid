using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class EnemyGrounded : EnemyBase
    {
        [Header("Settings")]
        [SerializeField] float wallDistance;
        [SerializeField] float wallEdgeOffset;
        [SerializeField] LayerMask groundLayer;

        [Header("Ground check settings")]
        [SerializeField, Range(.01f, .4f)] float checkDistance = .08f;
        [SerializeField, Range(.01f, .4f)] float sideMargin = .016f;
        [SerializeField, Range(.01f, 1f)] float frontDownwardsCheck = .1f;
        [SerializeField] bool canFlip;
        private Collider2D hurtbox;
        private bool wallInFront, onSlope, positionFix;
        public bool IsFacingRight => dir == 1;
        protected bool IsMoving => CurrentSpeed != 0;
        protected int upsideDown = 1;
        private float dir;
        private Vector2 slopePerp;

        protected new void Awake()
        {
            base.Awake();
            StickToGround();
            hurtbox = transform.Find("HurtBox").GetComponent<Collider2D>();
            dir = transform.eulerAngles.y == 0 ? 1 : -1;
            upsideDown = (Vector2)transform.up == Vector2.up ? 1 : -1;
        }
        protected void UpdateCheck()
        {
            if (Time.timeScale == 0)
                return;
            CheckGround();
            CheckWall();
        }
        protected void CheckWall()
        {
            Vector2 boxCastOrigin = new(
                hurtbox.bounds.center.x + hurtbox.bounds.extents.x * dir
                , hurtbox.bounds.center.y
            );

            RaycastHit2D wallHit = Physics2D.BoxCast(
                boxCastOrigin,
                new Vector2(wallDistance, hurtbox.bounds.size.y - wallEdgeOffset),
                0f,
                new Vector2(dir, 0),
                wallDistance,
                groundLayer
            );
            if (wallHit.collider != null && !onSlope)
            {
                float wallAngle = Vector2.Angle(wallHit.normal, Vector2.up);
                wallInFront = Mathf.RoundToInt(wallAngle) == 90 && wallHit.point.y > boxCastOrigin.y - wallDistance;
                if (wallInFront)
                    Flip();
            }

#if UNITY_EDITOR

            Vector2 topLeft = boxCastOrigin + new Vector2(0, (hurtbox.bounds.size.y - wallEdgeOffset) * 0.5f);
            Vector2 bottomLeft = boxCastOrigin - new Vector2(0, (hurtbox.bounds.size.y - wallEdgeOffset) * 0.5f);
            Vector2 topRight = topLeft + new Vector2(wallDistance * dir, 0);
            Vector2 bottomRight = bottomLeft + new Vector2(wallDistance * dir, 0);

            Debug.DrawRay(topLeft, topRight - topLeft, Color.red);
            Debug.DrawRay(topRight, bottomRight - topRight, Color.red);
            Debug.DrawRay(bottomRight, bottomLeft - bottomRight, Color.red);
            Debug.DrawRay(bottomLeft, topLeft - bottomLeft, Color.red);
#endif
        }
        protected void Flip()
        {
            base.SetVelocity(Vector2.zero);
            dir *= -1;
            if (canFlip) transform.RotateAround(transform.position, transform.up, 180);
            wallInFront = false;
        }
        protected void CheckGround()
        {
            Bounds boxBounds = hurtbox.bounds;
            Vector2 groundBox = new(boxBounds.center.x, boxBounds.center.y - boxBounds.extents.y * upsideDown);
            Vector2 frontRay = new(boxBounds.center.x + boxBounds.extents.x * dir, boxBounds.center.y - boxBounds.extents.y * upsideDown);
            RaycastHit2D frontHit = Physics2D.Raycast(frontRay, -transform.up, frontDownwardsCheck, groundLayer);
            RaycastHit2D middleHit = Physics2D.Raycast(groundBox, -transform.up, checkDistance, groundLayer);

            RaycastHit2D groundHit = Physics2D.BoxCast(groundBox,
                new Vector2(boxBounds.size.x - sideMargin, checkDistance),
                0f,
                -transform.up,
                0,
                groundLayer
            );

#if UNITY_EDITOR
            Debug.DrawRay(frontRay, -transform.up * frontDownwardsCheck, Color.yellow);
            Debug.DrawRay(groundBox, -transform.up * checkDistance, Color.blue);

            Vector2 boxSize = new(hurtbox.bounds.size.x - sideMargin, checkDistance);
            Debug.DrawRay(groundBox - boxSize / 2f, Vector2.right * boxSize.x, Color.green);
            Debug.DrawRay(groundBox + boxSize / 2f, Vector2.left * boxSize.x, Color.green);
            Debug.DrawRay(groundBox - boxSize / 2f, Vector2.up * boxSize.y, Color.green);
            Debug.DrawRay(groundBox + boxSize / 2f, Vector2.down * boxSize.y, Color.green);
#endif

            if (!frontHit.collider)
            {
                Flip();
                transform.position = middleHit.point;
            }

            if (middleHit)
            {
                float midGroundAngle = Vector2.SignedAngle(middleHit.normal * upsideDown, transform.up * upsideDown);
                slopePerp = Vector2.Perpendicular(middleHit.normal).normalized * upsideDown;
                if (slopePerp.y * dir < 0)
                    midGroundAngle *= -1;
                midGroundAngle = Mathf.RoundToInt(midGroundAngle);
                onSlope = midGroundAngle != 0;
                transform.position = new(transform.position.x, middleHit.point.y);
            }
            if (!positionFix && onSlope)
            {
                transform.position = new(transform.position.x, middleHit.point.y);
                positionFix = true;
            }
            else if (!onSlope && positionFix)
            {
                positionFix = false;
            }

        }
        protected void OnFixedUpdate()
        {
            if (onSlope)
                base.SetVelocity(new Vector2(-CurrentSpeed * slopePerp.x * dir, -CurrentSpeed * slopePerp.y) * slow);
            else
                base.SetVelocity(new Vector2(CurrentSpeed * dir, 0f) * slow);
        }
        void StickToGround()
        {
            transform.position = new(transform.position.x, transform.position.y + .04f);
            RaycastHit2D midHit = Physics2D.Raycast(transform.position, -transform.up, checkDistance, groundLayer);
            transform.position = midHit.point;
        }
    }
}