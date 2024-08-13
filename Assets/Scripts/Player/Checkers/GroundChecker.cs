using System.Collections;
using UnityEngine;
using System;

namespace MetroidDX.Player
{
    public class GroundChecker : MonoBehaviour
    {
        [SerializeField] CapsuleCollider2D capsule;
        [SerializeField] BoxCollider2D edgeCollider;
        [Header("Floor config")]
        [SerializeField] LayerMask groundLayer;
        [SerializeField, Range(.01f, .4f)] float overHeadCheck = .01f;
        [Header("Ground check settings")]
        [SerializeField, Range(.01f, .4f)] float checkDistance = .08f;
        [SerializeField, Range(.01f, .4f)] float wallDistance, wallEdgeOffset;
        [SerializeField, Range(.01f, .16f)] float frontRayXOrigin = .08f;
        [SerializeField, Range(.01f, 1f)] float frontDownwardsCheck = .1f;
        [SerializeField] PlayerController player;
        GroundCheck groundCheck;
        private bool firstAir, firstTouchingGround = true;
        private float curGroundDis;
        private Vector2 slopePerp;
        private bool onSlope;
        public bool IsGrounded { get; private set; } = true;
        private void Start()
        {
            curGroundDis = checkDistance;
            groundCheck = new(capsule, wallDistance, wallEdgeOffset, overHeadCheck);
        }
        private void OnShinesparkNone()
        {
        }
        public void OnPlayerHurt()
        {
            // isGrounded = firstGround = wallInFront = onSlope = false;
        }
        public void OnAir()
        {
            IsGrounded = onSlope = false;
        }
        public bool CheckWallInFront()
        {
            return groundCheck.CheckWallInFront(transform.right);
        }
        public bool CheckGroundOverHead()
        {
            return groundCheck.HasGroundOverHead();
        }

        public bool CheckGround(Rigidbody2D rigid)
        {
            Vector2 originPoint = capsule.bounds.min + .5f * capsule.bounds.size.x * Vector3.right + Vector3.down * curGroundDis / 2f;
            Vector2 frontRay = new(capsule.bounds.center.x + frontRayXOrigin * transform.right.x, capsule.bounds.min.y + .016f);

            RaycastHit2D frontHit = Physics2D.Raycast(frontRay, -transform.up, frontDownwardsCheck, groundLayer);
            RaycastHit2D middleHit = Physics2D.Raycast(originPoint, -transform.up, curGroundDis, groundLayer);

            RaycastHit2D groundHit = Physics2D.BoxCast(
                originPoint
                , new Vector2(capsule.bounds.size.x, curGroundDis)
                , 0f
                , -transform.up
                , 0
                , groundLayer
            );
#if UNITY_EDITOR

            Debug.DrawRay(frontRay, -transform.up * frontDownwardsCheck, Color.red);
            Debug.DrawRay(originPoint, -transform.up * curGroundDis, Color.blue);

            Vector2 boxSize = new(capsule.bounds.size.x, curGroundDis);
            Debug.DrawRay(originPoint - boxSize / 2f, Vector2.right * boxSize.x, Color.magenta);
            Debug.DrawRay(originPoint + boxSize / 2f, Vector2.left * boxSize.x, Color.magenta);
            Debug.DrawRay(originPoint - boxSize / 2f, Vector2.up * boxSize.y, Color.magenta);
            Debug.DrawRay(originPoint + boxSize / 2f, Vector2.down * boxSize.y, Color.magenta);
#endif
            bool isTouchingGround = groundHit.collider;
            if (!isTouchingGround)
                firstTouchingGround = false;

            IsGrounded = isTouchingGround;
            edgeCollider.enabled = !middleHit.collider;

            if (IsGrounded)
            {
                float frontGroundAngle = Vector2.SignedAngle(frontHit.normal, Vector2.up);
                Vector2 frontSlopePerp = Vector2.Perpendicular(frontHit.normal).normalized;
                if (frontSlopePerp.y * transform.right.x < 0)
                    frontGroundAngle *= -1;


                float midGroundAngle = Vector2.SignedAngle(middleHit.normal, Vector2.up);
                slopePerp = Vector2.Perpendicular(middleHit.normal).normalized;
                if (slopePerp.y * transform.right.x < 0)
                    midGroundAngle *= -1;

                midGroundAngle = Mathf.RoundToInt(midGroundAngle);
                frontGroundAngle = Mathf.RoundToInt(frontGroundAngle);

                if (frontGroundAngle != midGroundAngle && middleHit.collider && frontHit.collider)
                {
                    slopePerp = frontSlopePerp;
                    rigid.velocity = new Vector2(rigid.velocity.x * Mathf.Cos(frontGroundAngle * Mathf.Deg2Rad), rigid.velocity.y);
                }
                FirstGroundTouching(groundHit.point.y - .04f);
                onSlope = midGroundAngle != 0;
                return true;
            }
            else
            {
                FirstAir();
                return false;
            }
        }
        void FirstGroundTouching(float yPoint)
        {
            if (!firstTouchingGround)
            {
                player.OnGroundLand(new Vector3(transform.position.x, yPoint));
                curGroundDis = checkDistance;
                firstTouchingGround = true;
            }
            firstAir = false;
        }
        public void Enable()
        {
            enabled = true;
        }
        public void Disable()
        {
            enabled = false;
        }
        public Vector2 OnGroundMovement(float currentSpeed)
        {
            if (Mathf.Approximately(0, currentSpeed))
                return Vector2.zero;
            else if (onSlope)
                return -currentSpeed * slopePerp;
            else
                return Vector2.right * currentSpeed;
        }
        public void FirstAir()
        {
            if (!firstAir && enabled)
            {
                curGroundDis = checkDistance / 2;
                slopePerp = Vector2.zero;
                firstAir = true;
                OnAir();
            }
        }
    }
}