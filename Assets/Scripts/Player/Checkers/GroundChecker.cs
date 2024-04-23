using System.Collections;
using UnityEngine;
using System;
using MetroidDX.Game.Scenario;

namespace MetroidDX.Player
{
    public class GroundChecker : MonoBehaviour
    {
        [SerializeField] CapsuleCollider2D capsule;
        [SerializeField] BoxCollider2D edgeCollider;
        [SerializeField] PlayerPowerState playerPowerState;
        [Header("Floor config")]
        [SerializeField] LayerMask groundLayer;
        [SerializeField, Range(.01f, .4f)] float overHeadCheck = .01f;
        [Header("Ground check settings")]
        [SerializeField, Range(.01f, .4f)] float checkDistance = .08f;
        [SerializeField, Range(.01f, .4f)] float wallDistance, wallEdgeOffset;
        [SerializeField, Range(.01f, .16f)] float frontRayXOrigin = .08f;
        [SerializeField, Range(.01f, 1f)] float frontDownwardsCheck = .1f;
        [SerializeField] PlayerController player;
        private Rigidbody2D rigid;
        private bool firstAir, firstTouchingGround = true;
        private float curGroundDis;
        private Vector2 slopePerp;
        private bool onSlope;
        private Vector2 dir;
        public bool isGrounded { get; private set; } = true;
        public bool wallInFront { get; private set; }
        public bool groundOverHead
        {
            get
            {
                Vector2 topSide = new(capsule.bounds.center.x, capsule.bounds.max.y + .01f);
                Vector2 size = new(capsule.size.x - .04f, overHeadCheck);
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
        }

        private void Start()
        {
            rigid = GetComponent<Rigidbody2D>();
            curGroundDis = checkDistance;
            dir = transform.right;
        }
        private void OnEnable()
        {
            StartCoroutine(nameof(PutOnGround));
        }
        private void OnDisable()
        {
            StopAllCoroutines();
        }
        private void OnShinesparkNone()
        {
        }
        private IEnumerator PutOnGround()
        {
            while (!isGrounded)
            {
                RaycastHit2D midHit = Physics2D.Raycast(
                    transform.position
                    , -transform.up
                    , curGroundDis * 2
                    , groundLayer
                );
                if (midHit)
                {
                    transform.position = midHit.point;
                    isGrounded = true;
                }
                yield return new WaitForEndOfFrame();
            }
        }

        public void CheckWallInFront()
        {
            if (playerPowerState.currentPower == PowerState.Shinespark)
                return;

            Vector2 boxCastOrigin = new(
                capsule.bounds.center.x + capsule.bounds.extents.x * dir.x
                , capsule.bounds.center.y
            );

            RaycastHit2D wallHit = Physics2D.BoxCast(
                boxCastOrigin,
                new Vector2(wallDistance, capsule.bounds.size.y - wallEdgeOffset),
                0f,
                Vector2.right * dir,
                wallDistance,
                groundLayer
            );
#if UNITY_EDITOR

            Vector2 topLeft = boxCastOrigin + new Vector2(0, (capsule.bounds.size.y - wallEdgeOffset) * 0.5f);
            Vector2 bottomLeft = boxCastOrigin - new Vector2(0, (capsule.bounds.size.y - wallEdgeOffset) * 0.5f);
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
                wallInFront = 90 - angle <= .1f;
                return;
            }
            wallInFront = false;
        }
        public void OnPlayerHurt()
        {
            // isGrounded = firstGround = wallInFront = onSlope = false;
        }
        public void OnAir()
        {
            isGrounded = wallInFront = onSlope = false;
        }

        Vector2 GetHurtboxMid()
        {
            float centerX = capsule.bounds.center.x;
            float minY = capsule.bounds.min.y + .026f;
            return new(centerX, minY);
        }
        public void CheckGround(float xInput)
        {
            if (playerPowerState.currentPower == PowerState.Shinespark)
                return;
            SetDirection(xInput);
            Vector2 hurtboxMid = GetHurtboxMid();
            Vector2 frontRay = new(capsule.bounds.center.x + frontRayXOrigin * dir.x, capsule.bounds.min.y + .026f);

            RaycastHit2D frontHit = Physics2D.Raycast(frontRay, -transform.up, frontDownwardsCheck, groundLayer);
            RaycastHit2D middleHit = Physics2D.Raycast(hurtboxMid, -transform.up, curGroundDis, groundLayer);

            RaycastHit2D groundHit = Physics2D.BoxCast(hurtboxMid
                , new Vector2(capsule.bounds.size.x, curGroundDis)
                , 0f
                , -transform.up
                , 0
                , groundLayer
            );
#if UNITY_EDITOR

            Debug.DrawRay(frontRay, -transform.up * frontDownwardsCheck, Color.red);
            Debug.DrawRay(hurtboxMid, -transform.up * curGroundDis, Color.blue);

            Vector2 boxSize = new(capsule.bounds.size.x, curGroundDis);
            Debug.DrawRay(hurtboxMid - boxSize / 2f, Vector2.right * boxSize.x, Color.green);
            Debug.DrawRay(hurtboxMid + boxSize / 2f, Vector2.left * boxSize.x, Color.green);
            Debug.DrawRay(hurtboxMid - boxSize / 2f, Vector2.up * boxSize.y, Color.green);
            Debug.DrawRay(hurtboxMid + boxSize / 2f, Vector2.down * boxSize.y, Color.green);
#endif

            isGrounded = groundHit.collider;

            if (!isGrounded)
                firstTouchingGround = groundHit.collider;

            edgeCollider.enabled = isGrounded && !middleHit.collider;

            CheckWallInFront();

            if (isGrounded)
            {
                float frontGroundAngle = Vector2.SignedAngle(frontHit.normal, Vector2.up);
                Vector2 frontSlopePerp = Vector2.Perpendicular(frontHit.normal).normalized;
                if (frontSlopePerp.y * dir.x < 0)
                    frontGroundAngle *= -1;


                float midGroundAngle = Vector2.SignedAngle(middleHit.normal, Vector2.up);
                slopePerp = Vector2.Perpendicular(middleHit.normal).normalized;
                if (slopePerp.y * dir.x < 0)
                    midGroundAngle *= -1;

                midGroundAngle = Mathf.RoundToInt(midGroundAngle);
                frontGroundAngle = Mathf.RoundToInt(frontGroundAngle);

                if (frontGroundAngle != midGroundAngle && middleHit.collider && frontHit.collider)
                {
                    slopePerp = frontSlopePerp;
                    FirstGroundTouching(GetHitYPoint(frontHit));
                }
                FirstGroundTouching(GetHitYPoint(groundHit));
                onSlope = midGroundAngle != 0;
            }
            else
            {
                FirstAir();
            }
        }
        float GetHitYPoint(RaycastHit2D hit) => hit.point.y;
        void FirstGroundTouching(float yPoint)
        {
            if (!firstTouchingGround)
            {
                transform.position = new Vector3(transform.position.x, yPoint);
                player.OnGroundLand();
                curGroundDis = checkDistance;
                firstTouchingGround = true;
            }
            firstAir = false;
        }
        public Vector2 OnGroundMovement(float currentSpeed)
        {
            if (wallInFront)
                return Vector2.up * rigid.velocity.y;
            if (Mathf.Approximately(0, currentSpeed))
                return Vector2.zero;
            else if (onSlope)
                return new Vector2(-currentSpeed * slopePerp.x, -currentSpeed * slopePerp.y);
            else
                return new Vector2(currentSpeed, 0f);
        }
        public void FirstAir()
        {
            if (!firstAir && enabled)
            {
                slopePerp = Vector2.zero;
                rigid.velocity = Vector2.zero;
                firstAir = true;
                OnAir();
            }
        }
        private void SetDirection(float xInput)
        {
            if (xInput == 0 && dir.x == 1) dir.x = 1;
            else if (xInput == 0 && dir.x == -1) dir.x = -1;
            if (xInput != 0)
                dir.x = MathF.Sign(xInput);
        }
    }
}