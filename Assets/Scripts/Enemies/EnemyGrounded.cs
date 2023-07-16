using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemy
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
        private float boxWidth => hurtbox.bounds.extents.x;
        public bool facingRight { get; private set; }
        public bool isGrounded { get; private set; }
        private float dir;
        protected Vector2 velocity { get; private set; }

        protected new void Awake()
        {
            base.Awake();
            hurtbox = transform.Find("HurtBox").GetComponent<Collider2D>();
            if (transform.eulerAngles.y == 0) { dir = 1; facingRight = true; }
            else { facingRight = false; dir = -1; }
        }
        protected void UpdateCheck()
        {
            CheckGround();
            CheckWall();
            if (wallInFront) Flip();
        }
        protected void CheckWall()
        {
            RaycastHit2D wallHit = Physics2D.BoxCast(
                new Vector2(hurtbox.bounds.center.x + (hurtbox.bounds.size.x / 2) * dir, hurtbox.bounds.center.y)
                , new Vector2(wallDistance, hurtbox.bounds.size.y - wallEdgeOffset)
                , 0f
                , new Vector2(dir, 0)
                , wallDistance
                , groundLayer
            );
            int wallAngle = Mathf.RoundToInt(Vector2.Angle(wallHit.normal, Vector2.up));
            wallInFront = wallHit && wallAngle % 90 == 0 && !onSlope;

        }
        protected void Flip()
        {
            facingRight = !facingRight;
            dir = facingRight ? 1 : -1;
            transform.position = new Vector3(transform.position.x + (boxWidth / 2) * dir, transform.position.y, 0);
            if (canFlip) transform.RotateAround(transform.position, transform.up, 180);
            wallInFront = false;
        }
        protected void CheckGround()
        {
            Vector2 hurtboxMid = new Vector2(hurtbox.bounds.center.x, hurtbox.bounds.min.y + .02f);
            Vector2 frontRay = new Vector2(hurtbox.bounds.max.x * dir, hurtbox.bounds.min.y + .02f);
            RaycastHit2D frontHit = Physics2D.Raycast(frontRay, -transform.up, frontDownwardsCheck, groundLayer);
            RaycastHit2D middleHit = Physics2D.Raycast(hurtboxMid, -transform.up, checkDistance, groundLayer);

            RaycastHit2D groundHit = Physics2D.BoxCast(hurtboxMid
                , new Vector2(hurtboxMid.x - sideMargin, hurtboxMid.y * checkDistance)
                , 0f
                , -transform.up
                , groundLayer
            );
            Debug.DrawRay(frontRay, -transform.up * frontDownwardsCheck, Color.red);
            Debug.DrawRay(hurtboxMid, -transform.up * checkDistance, Color.blue);

            Vector2 boxSize = new Vector2(hurtbox.bounds.size.x - sideMargin, checkDistance);
            Debug.DrawRay(hurtboxMid - boxSize / 2f, Vector2.right * boxSize.x, Color.green);
            Debug.DrawRay(hurtboxMid + boxSize / 2f, Vector2.left * boxSize.x, Color.green);
            Debug.DrawRay(hurtboxMid - boxSize / 2f, Vector2.up * boxSize.y, Color.green);
            Debug.DrawRay(hurtboxMid + boxSize / 2f, Vector2.up * boxSize.y, Color.green);

            isGrounded = groundHit;
            float xVelocity = currentSpeed * dir;
            if (!frontHit)
            {
                Flip();
                return;
            }

            if (middleHit)
            {
                float midGroundAngle = Vector2.SignedAngle(middleHit.normal, Vector2.up);
                Vector2 slopePerp = Vector2.Perpendicular(middleHit.normal).normalized;

                print(slopePerp);
                if (slopePerp.y * dir < 0)
                    midGroundAngle *= -1;

                onSlope = midGroundAngle != 0;
                velocity = new Vector2(-xVelocity * slopePerp.x, -xVelocity * slopePerp.y) * Time.deltaTime;
            }
            else
            {
                onSlope = false;
                velocity = new Vector2(xVelocity, 0f) * Time.deltaTime;
                transform.position = new Vector3(transform.position.x, groundHit.point.y);
            }
            if (!positionFix && onSlope)
            {
                transform.position = new Vector3(transform.position.x, groundHit.point.y);
                positionFix = true;
            }
            else if (!onSlope && positionFix)
            {
                positionFix = false;
            }

        }
    }
}