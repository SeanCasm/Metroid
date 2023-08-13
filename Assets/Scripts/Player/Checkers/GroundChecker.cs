using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
using System;

namespace MetroidDX.Player
{
    public class GroundChecker : MonoBehaviour
    {
        [SerializeField] CapsuleCollider2D capsule;
        [SerializeField] BoxCollider2D edgeCollider;
        [SerializeField] JumpController jumpController;
        [SerializeField] PlayerController playerController;
        [Header("Floor config")]
        [SerializeField] LayerMask groundLayer;
        [SerializeField, Range(.01f, .4f)] float overHeadCheck = .01f;
        [Header("Ground check settings")]
        [SerializeField, Range(.01f, .4f)] float checkDistance = .08f;
        [SerializeField, Range(.01f, .4f)] float wallDistance, wallEdgeOffset;
        [SerializeField, Range(.01f, .4f)] float sideMargin = .016f;
        [SerializeField, Range(.01f, 1f)] float frontDownwardsCheck = .1f;
        private Rigidbody2D rigid;
        private bool firstGround, firstAir, firstSlope;
        private float curGroundDis;
        private Vector2 slopePerp;
        public bool onSlope { get; private set; }
        private float dir = 1;
        public bool isGrounded { get; private set; } = true;
        public bool wallInFront { get; private set; }
        public bool canCheckGround { get; set; } = true;
        public bool groundOverHead
        {
            get
            {
                Vector2 topSide = new Vector2(capsule.bounds.center.x, capsule.bounds.max.y + .01f);
                Vector2 size = new Vector2(capsule.size.x, overHeadCheck);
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
        }
        private void OnEnable()
        {
            PlayerEvents.current.onResetController += OnAir;
            StartCoroutine(nameof(PutOnGround));
        }
        private void OnDisable()
        {
            PlayerEvents.current.onResetController -= OnAir;
            StopAllCoroutines();
        }
        private void OnShinesparkNone()
        {
            canCheckGround = true;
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
        private IEnumerator FixLand(float yGround)
        {
            float spinOffset
            = jumpController.jumpType == JumpType.Moving
            && !playerController.isOnMorphball
            ? capsule.size.y / 2
            : 0;
            yield return new WaitForEndOfFrame();
            if (jumpController.jumpType == JumpType.Moving && !playerController.isOnMorphball)
            {
                rigid.MovePosition(new Vector2(rigid.position.x, yGround + spinOffset));
                RaycastHit2D midHit = Physics2D.Raycast(
                        transform.position
                        , -transform.up
                        , curGroundDis
                        , groundLayer
                    );
                if (midHit)
                    transform.position = midHit.point;
            }
            isGrounded = true;
            yield return new WaitForEndOfFrame();
            jumpController.FirstOnGround();

        }
        public bool CheckWallInFront(float dir)
        {
            Vector2 boxCastOrigin = new Vector2(
                capsule.bounds.center.x + capsule.bounds.extents.x * dir
                , capsule.bounds.center.y
            );

            RaycastHit2D wallHit = Physics2D.BoxCast(
                boxCastOrigin,
                new Vector2(wallDistance, capsule.bounds.size.y - wallEdgeOffset),
                0f,
                new Vector2(dir, 0),
                0,
                groundLayer
            );

            float wallAngle = Vector2.Angle(wallHit.normal, Vector2.up);
#if UNITY_EDITOR

            Vector2 topLeft = boxCastOrigin + new Vector2(0, (capsule.bounds.size.y - wallEdgeOffset) * 0.5f);
            Vector2 bottomLeft = boxCastOrigin - new Vector2(0, (capsule.bounds.size.y - wallEdgeOffset) * 0.5f);
            Vector2 topRight = topLeft + new Vector2(wallDistance * dir, 0);
            Vector2 bottomRight = bottomLeft + new Vector2(wallDistance * dir, 0);

            Debug.DrawRay(topLeft, topRight - topLeft, Color.red);
            Debug.DrawRay(topRight, bottomRight - topRight, Color.red);
            Debug.DrawRay(bottomRight, bottomLeft - bottomRight, Color.red);
            Debug.DrawRay(bottomLeft, topLeft - bottomLeft, Color.red);
#endif
            wallInFront = wallHit && Mathf.Round(Vector2.Angle(wallHit.normal, Vector2.up)) == 90;
            return wallInFront;
        }
        public void OnAir()
        {
            // curGroundDis = aircheckDistance;
            canCheckGround = isGrounded = firstGround = wallInFront = onSlope = false;
        }
        public void CheckGround(float xInput, float slow, Action firstOnGroundCallback = null)
        {
            SetDirection(xInput);
            if (!canCheckGround)
                return;
            float centerX = capsule.bounds.center.x;
            float minY = capsule.bounds.min.y;
            Vector2 hurtboxMid = new Vector2(centerX, minY);
            Vector2 frontRay = new Vector2(centerX + capsule.bounds.extents.x * dir, minY);
            RaycastHit2D frontHit = Physics2D.Raycast(frontRay, -transform.up, frontDownwardsCheck, groundLayer);
            RaycastHit2D middleHit = Physics2D.Raycast(hurtboxMid, -transform.up, curGroundDis, groundLayer);

            RaycastHit2D groundHit = Physics2D.BoxCast(hurtboxMid
                , new Vector2(sideMargin * 2f, curGroundDis)
                , 0f
                , -transform.up
                , 0
                , groundLayer
            );
#if UNITY_EDITOR

            Debug.DrawRay(frontRay, -transform.up * frontDownwardsCheck, Color.red);
            Debug.DrawRay(hurtboxMid, -transform.up * curGroundDis, Color.blue);

            Vector2 boxSize = new Vector2(capsule.bounds.size.x - sideMargin, curGroundDis);
            Debug.DrawRay(hurtboxMid - boxSize / 2f, Vector2.right * boxSize.x, Color.green);
            Debug.DrawRay(hurtboxMid + boxSize / 2f, Vector2.left * boxSize.x, Color.green);
            Debug.DrawRay(hurtboxMid - boxSize / 2f, Vector2.up * boxSize.y, Color.green);
            Debug.DrawRay(hurtboxMid + boxSize / 2f, Vector2.down * boxSize.y, Color.green);
#endif

            isGrounded = groundHit.collider != null;

            edgeCollider.enabled = !frontHit && isGrounded;
            if (isGrounded)
                CheckWallInFront(dir);

            if (middleHit)
            {
                float midGroundAngle = Vector2.SignedAngle(middleHit.normal, Vector2.up);
                slopePerp = Vector2.Perpendicular(middleHit.normal).normalized;
                if (slopePerp.y * dir < 0)
                    midGroundAngle *= -1;

                int maxSlopeAngle = 45;
                midGroundAngle = Mathf.RoundToInt(midGroundAngle);
#if UNITY_EDITOR
                // print($"dir: {dir} - slopePerp: {slopePerp} - midGroundAngle: {midGroundAngle} - maxSlopeAngle: {maxSlopeAngle} ");
#endif
                onSlope = Mathf.Approximately(Mathf.Abs(midGroundAngle), maxSlopeAngle);
                if (onSlope && xInput == 0)
                    rigid.velocity = Vector2.zero;
                // transform.position = new Vector3(transform.position.x, middleHit.point.y);
            }
            if (!firstSlope && onSlope)
            {
                rigid.velocity = new Vector2(rigid.velocity.x, 0);
                rigid.MovePosition(new Vector3(transform.position.x, middleHit.point.y));
                firstSlope = true;
            }
            else if (!onSlope && firstSlope)
                firstSlope = false;

            if (isGrounded) OnGround(groundHit);
            else FirstAir();

            void OnGround(RaycastHit2D raycastHit2D)
            {
                if (!firstGround)
                {
                    if (firstOnGroundCallback != null)
                        firstOnGroundCallback();
                    curGroundDis = checkDistance;
                    edgeCollider.enabled = false;
                    StartCoroutine(nameof(FixLand), raycastHit2D.point.y);
                    firstGround = true;
                }
                firstAir = false;
            }
        }
        public Vector2 OnGroundMovement(float currentSpeed)
        {
            if (onSlope && Mathf.Approximately(0, currentSpeed))
                return new Vector2(currentSpeed, 0);

            if (onSlope)
                return new Vector2(-currentSpeed * slopePerp.x, -currentSpeed * slopePerp.y);
            else
                return new Vector2(currentSpeed, 0f);
        }
        internal void FirstAir()
        {
            if (!firstAir)
            {
                edgeCollider.enabled = true;
                rigid.bodyType = RigidbodyType2D.Dynamic;
                slopePerp = Vector2.zero;
                rigid.velocity = new Vector2(rigid.velocity.x, 0);
                firstAir = true;

                OnAir();
            }
        }
        private void SetDirection(float xInput)
        {
            if (xInput == 0 && dir == 1) dir = 1;
            else if (xInput == 0 && dir == -1) dir = -1;
            if (xInput != 0)
                dir = MathF.Sign(xInput);
        }
    }
}