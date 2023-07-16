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
        [Header("Floor config")]
        [SerializeField] LayerMask groundLayer;
        [SerializeField] float overHeadCheck = .01f;
        [SerializeField, Range(.001f, .22f)] float slopeFrontRay = 0.08f, slopeBackRay = 0.08f, groundHitSlope;
        [SerializeField, Range(-1, 1.5f)] float slopeEdgesOffset;
        [SerializeField] float wallDistance, wallEdgeOffset, edgesOffset;
        [SerializeField, Range(.001f, .88f)] float groundDistance = 0.18f, airGroundDistance = .125f;
        [SerializeField] PlayerRunning playerRunning;
        private RaycastHit2D frontHit, backHit;
        private Rigidbody2D rigid;
        private bool isLanding, firstAir;
        public bool isGrounded { get; private set; }
        float frontAngle = 0, midGroundAngle = 0, backAngle = 0, curGroundDis;
        private Vector2 frontRay, posBackRay, slopePerp;
        public bool onSlope { get; set; }
        public bool wallInFront { get; private set; }
        public bool canCheckGround { get; set; } = true;
        public bool groundOverHead
        {
            get
            {
                Vector2 topSide = new Vector2(capsule.bounds.center.x, capsule.bounds.max.y + .005f);
                Vector2 size = new Vector2(capsule.size.x, overHeadCheck);
                // Vector2 topLeft = topSide + new Vector2(-size.x / 2f, 0);
                // Vector2 topRight = topSide + new Vector2(size.x / 2f, 0);
                // Vector2 bottomLeft = topLeft + new Vector2(0, -size.y);
                // Vector2 bottomRight = topRight + new Vector2(0, -size.y);

                // Debug.DrawLine(topLeft, topRight, Color.red);
                // Debug.DrawLine(topRight, bottomRight, Color.red);
                // Debug.DrawLine(bottomRight, bottomLeft, Color.red);
                // Debug.DrawLine(bottomLeft, topLeft, Color.red);
                return Physics2D.BoxCast(topSide, size, 0, Vector2.up, 0, groundLayer);
            }
        }

        private void Start()
        {
            rigid = GetComponent<Rigidbody2D>();
            curGroundDis = groundDistance;
        }
        private void OnEnable()
        {
            PlayerEvents.current.onResetController += OnAir;
        }
        private void OnDisable()
        {
            PlayerEvents.current.onResetController -= OnAir;
        }
        public void SlopeMovement(float xInput, float xVelocity)
        {
            if (xInput == 0 || wallInFront)
            {
                rigid.velocity = Vector2.zero;
                return;
            }
            rigid.velocity = (!onSlope) ?
            new Vector2(xVelocity, 0f) :
            new Vector2(-xVelocity * slopePerp.x, -xVelocity * slopePerp.y);

            if ((frontAngle == 0 && backAngle != 0 && midGroundAngle == 0) &&
            ((frontHit.point.y > backHit.point.y) ||
            (frontHit.point.y < backHit.point.y)))
            {
                transform.position.Set(frontHit.point.x, frontHit.point.y, 0);
                rigid.SetVelocity(new Vector2(rigid.velocity.x, 0f));
            }
        }
        private void OnShinesparkNone()
        {
            canCheckGround = true;
        }
        private IEnumerator FixLand(float yGround)
        {
            yield return new WaitForEndOfFrame();
            rigid.MovePosition(new Vector2(rigid.position.x, yGround));
            isGrounded = true;
        }
        internal void FloorCheck(float xInput, float slow, Action firstOnGroundCallback)
        {
            if (!canCheckGround)
                return;

            float groundDisRunning = playerRunning.isRunning ? curGroundDis * 1.35f : curGroundDis;
            RaycastHit2D raycastHit2D = Physics2D.BoxCast(new Vector2(capsule.bounds.center.x, capsule.bounds.min.y),
            new Vector2(capsule.bounds.size.x / edgesOffset, groundDisRunning), 0f,
            Vector2.down, groundDisRunning, groundLayer);
            if (raycastHit2D.collider != null)
                Debug.DrawRay(raycastHit2D.point, Vector2.down * groundDisRunning, Color.red);

            if (raycastHit2D) OnGround(raycastHit2D);
            else curGroundDis = airGroundDistance;

            void OnGround(RaycastHit2D raycastHit2D)
            {

                if (!isLanding)
                {
                    firstOnGroundCallback();
                    curGroundDis = groundDistance;
                    edgeCollider.enabled = false;
                    StartCoroutine(nameof(FixLand), raycastHit2D.point.y);
                }
                if (onSlope && xInput == 0) rigid.gravityScale = 0;
                else if (!onSlope || xInput != 0) rigid.gravityScale = 1 * slow;

                firstAir = false;
                isLanding = true;
            }
        }
        internal void WallAndSlopeCheck(float xInput)
        {
            CheckWallInFront(xInput);
            CheckSlopesAndEdges(xInput);
        }
        void CheckWallInFront(float xInput)
        {
            RaycastHit2D wallHit = Physics2D.BoxCast(
                new Vector2(capsule.bounds.max.x * xInput, capsule.bounds.center.y),
                new Vector2(
                    wallDistance, capsule.bounds.size.y - wallEdgeOffset), 0f,
                    new Vector2(xInput, 0), wallDistance, groundLayer
            );

            Debug.DrawRay(new Vector2(
                capsule.bounds.max.x * xInput, capsule.bounds.center.y),
                new Vector2(xInput, 0) * wallDistance, Color.blue
            );
            wallInFront = wallHit && Mathf.Round(Vector2.Angle(wallHit.normal, Vector2.up)) == 90;
        }
        public void OnAir()
        {
            curGroundDis = airGroundDistance;
            isGrounded = isLanding = wallInFront = onSlope = false;
        }
        internal void CheckSlopesAndEdges(float xInput)
        {
            Vector2 capsuleMid = new Vector2(capsule.bounds.center.x, capsule.bounds.min.y);
            frontRay = new Vector2(
                transform.position.x + capsule.size.x / 2 * (xInput - slopeEdgesOffset),
                capsule.bounds.min.y + .02f
            );
            RaycastHit2D frontHit = Physics2D.Raycast(frontRay, Vector2.down, groundHitSlope, groundLayer);
            RaycastHit2D middleHit = Physics2D.Raycast(capsuleMid, Vector2.down, groundHitSlope, groundLayer);

            if (frontHit && middleHit)
            {
                frontAngle = Vector2.SignedAngle(frontHit.normal, Vector2.up);
                midGroundAngle = Vector2.SignedAngle(middleHit.normal, Vector2.up);
                slopePerp = Vector2.Perpendicular(frontHit.normal).normalized;

                if (slopePerp.y * xInput < 0)
                    frontAngle *= -1;

                onSlope = (frontAngle != 0) || (midGroundAngle != 0);
            }
            else
            {
                onSlope = false;
            }

            posBackRay = new Vector2(transform.position.x - capsule.size.x / 2 * (xInput - slopeEdgesOffset), capsule.bounds.min.y + .02f);

            this.frontHit = Physics2D.Raycast(frontRay, Vector2.down, slopeFrontRay, groundLayer);
            backHit = Physics2D.Raycast(posBackRay, Vector2.down, slopeBackRay, groundLayer);

            if ((!this.frontHit || !backHit) && !middleHit && !onSlope)
                edgeCollider.enabled = true;
            else
                edgeCollider.enabled = false;
        }

        internal void FirstAir()
        {
            if (!firstAir)
            {
                rigid.gravityScale = 1;
                edgeCollider.enabled = true;
                firstAir = true;

                OnAir();
            }
        }
        private void CancelAndInvoke(string method, float time)
        {
            CancelInvoke(method);
            Invoke(method, time);
        }
    }
}