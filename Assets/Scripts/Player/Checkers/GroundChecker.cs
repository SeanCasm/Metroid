using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
using MetroidDX.Player.Habilities;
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
        [SerializeField, Range(.001f, .88f)] float groundDistance = 0.18f, airGroundDistance = 0.18f;
        [SerializeField] PlayerRunning playerRunning;
        private RaycastHit2D frontHit, backHit;
        private Rigidbody2D rigid;
        private bool isLanding, firstAir;
        public bool isGrounded { get; set; }
        float frontAngle = 0, slopeAngle = 0, backAngle = 0, curGroundDis;
        private Vector2 posFrontRay, posBackRay, slopePerp;
        public bool onSlope { get; set; }
        public bool wallInFront { get; private set; }
        public bool checkFloor { get; set; } = true;
        public bool groundOverHead
        {
            get
            {
                Debug.DrawRay(capsule.bounds.max, Vector2.up * overHeadCheck, Color.blue);
                return Physics2D.Raycast(capsule.bounds.max, Vector2.up, overHeadCheck, groundLayer);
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
        internal void OnGroundSpeed(float xInput, float xVelocity)
        {
            if (xInput != 0 && !wallInFront)
                SlopeMovement(xVelocity);
        }
        private void SlopeMovement(float xVelocity)
        {
            rigid.velocity = (!onSlope) ?
            new Vector2(xVelocity, 0f) :
            new Vector2(-xVelocity * slopePerp.x, -xVelocity * slopePerp.y);

            if ((frontAngle == 0 && backAngle != 0 && slopeAngle == 0) &&
            ((frontHit.point.y > backHit.point.y) ||
            (frontHit.point.y < backHit.point.y)))
            {
                transform.position.Set(frontHit.point.x, frontHit.point.y, 0);
                rigid.SetVelocity(new Vector2(rigid.velocity.x, 0f));
            }
        }
        private void OnShinesparkNone()
        {
            checkFloor = true;
        }
        internal void SetFloorChecking(float xInput, float slow, Action<float> firstOnGroundCallback)
        {
            if (checkFloor)
            {
                float groundDisRunning = playerRunning.isRunning ? curGroundDis * 1.35f : curGroundDis;
                RaycastHit2D raycastHit2D = Physics2D.BoxCast(new Vector2(capsule.bounds.center.x, capsule.bounds.min.y),
                new Vector2(capsule.bounds.size.x / edgesOffset, groundDisRunning), 0f,
                Vector2.down, groundDisRunning, groundLayer);

                isGrounded = raycastHit2D;

                if (raycastHit2D)
                    OnGround(raycastHit2D, xInput, slow, firstOnGroundCallback);
                else
                    curGroundDis = airGroundDistance;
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
                new Vector2(capsule.bounds.center.x + (capsule.size.x / 2) * xInput, capsule.bounds.center.y),
                new Vector2(wallDistance, capsule.bounds.size.y - wallEdgeOffset), 0f, new Vector2(xInput, 0), wallDistance, groundLayer
            );

            Debug.DrawRay(new Vector2(capsule.bounds.center.x + (capsule.size.x / 2) * xInput, capsule.bounds.center.y), new Vector2(xInput, 0) * wallDistance, Color.blue);
            wallInFront = wallHit && Mathf.Round(Vector2.Angle(wallHit.normal, Vector2.up)) == 90;
        }
        public void OnAir()
        {
            checkFloor = isGrounded = isLanding = wallInFront = onSlope = false;
            CancelAndInvoke(nameof(CheckFloor), .25f);
        }
        internal void CheckSlopesAndEdges(float xInput)
        {
            Vector2 v = new Vector2(capsule.bounds.min.x + capsule.size.x / 2, capsule.bounds.min.y);
            posFrontRay = new Vector2(transform.position.x + capsule.size.x / 2 * (xInput - slopeEdgesOffset), capsule.bounds.min.y + .02f);
            RaycastHit2D hit2D = Physics2D.Raycast(posFrontRay, Vector2.down, groundHitSlope, groundLayer);
            RaycastHit2D hit = Physics2D.Raycast(v, Vector2.down, groundHitSlope, groundLayer);

            if (hit2D && hit)
            {
                frontAngle = Vector2.Angle(hit2D.normal, Vector2.up);
                slopeAngle = Vector2.Angle(hit.normal, Vector2.up);
                slopePerp = Vector2.Perpendicular(hit2D.normal).normalized;
                if ((slopePerp.y < 0 && xInput < 0) || (slopePerp.y > 0 && xInput > 0)) frontAngle *= -1;

                if ((frontAngle != 0) || (frontAngle == 0 && slopeAngle != 0) || slopeAngle != 0)
                    onSlope = true;
                else if (frontAngle == 0 && slopeAngle == 0 && backAngle == 0)
                {
                    onSlope = false;
                }

            }

            posBackRay = new Vector2(transform.position.x - capsule.size.x / 2 * (xInput - slopeEdgesOffset), capsule.bounds.min.y + .02f);

            frontHit = Physics2D.Raycast(posFrontRay, Vector2.down, slopeFrontRay, groundLayer);
            backHit = Physics2D.Raycast(posBackRay, Vector2.down, slopeBackRay, groundLayer);
            if (frontHit && backHit)
            {
                frontAngle = Vector2.Angle(frontHit.normal, Vector2.up);
                backAngle = Vector2.Angle(backHit.normal, Vector2.up);
            }

            if ((!frontHit || !backHit) && !hit && !onSlope)
            { // enable the edge collider when player is on ground edge
                edgeCollider.enabled = true;
                edgeCollider.transform.localPosition = new Vector3(0, 0.075f / 2);
            }
            else edgeCollider.enabled = false;
        }
        private void OnGround(RaycastHit2D raycastHit2D, float xInput, float slow, Action<float> firstOnGroundCallback)
        {
            if (!isLanding)
            {
                firstOnGroundCallback(raycastHit2D.point.y);
                curGroundDis = groundDistance;
            }

            if (xInput == 0) rigid.velocity = Vector2.zero;

            if (onSlope && xInput == 0)
                rigid.gravityScale = 0;
            else if (!onSlope || xInput != 0)
                rigid.gravityScale = 1 * slow;
                
            firstAir = false;
            isLanding = true;
        }
        internal void FirstAir(bool onSpin, float spriteCenter)
        {
            if (!firstAir)
            {
                rigid.velocity = Vector2.zero;
                rigid.gravityScale = 1;
                edgeCollider.enabled = false;
                firstAir = true;
                OnAir();
            }
        }
        void CheckFloor() => checkFloor = true;
        private void CancelAndInvoke(string method, float time)
        {
            CancelInvoke(method);
            Invoke(method, time);
        }
    }
}