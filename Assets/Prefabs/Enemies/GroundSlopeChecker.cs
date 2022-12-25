using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
namespace MetroidDX.Enemy
{
    public class GroundSlopeChecker : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] float wallDistance;
        [SerializeField] float wallEdgeOffset;
        [SerializeField] LayerMask groundLayer;
        [SerializeField, Range(.01f, 1f)] float slopeFrontRay = 0.08f;
        [SerializeField, Range(.01f, 1f)] float groundHitSlope;
        [SerializeField] bool canFlip;
        private Vector2 slopePerp;
        private RaycastHit2D frontHit, slopeHit, midHit;
        private float slopeAngle, frontAngle;
        private bool wallInFront, onSlope;
        private float spriteWidth => spriteRenderer.bounds.extents.x;
        public float xVelocity { get; private set; }
        public bool facingRight { get; private set; }
        public bool onGround { get; private set; }
        private SpriteRenderer spriteRenderer;
        private float dir;
        private EnemyBase enemyBase;
        private Rigidbody2D rigid;

        private void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            enemyBase = GetComponent<EnemyBase>();
            rigid = GetComponent<Rigidbody2D>();
            if (transform.eulerAngles.y == 0) { dir = 1; facingRight = true; }
            else { facingRight = false; dir = -1; }
            enabled = false;
        }
        void Update()
        {
            if (Time.timeScale > 0)
            {
                CheckGround();
                CheckWall();
                if (wallInFront) Flip();
            }
        }
        private void CheckGround()
        {
            RaycastHit2D hit2D = Physics2D.Raycast(
                new Vector2(spriteRenderer.bounds.center.x + (spriteWidth / 2) * dir
                , transform.position.y + .05f)
                , -transform.up, groundHitSlope
                , groundLayer
            );
            // Debug.DrawRay(new Vector2(spriteRenderer.bounds.center.x + (spriteWidth / 2) * dir, transform.position.y + .05f), -transform.up * groundHitSlope * 2, Color.green);
            if (!hit2D)
            {
                onGround = false;
                Flip();
            }
            else
            {
                onGround = true;
                CheckSlopes();
            }
        }
        private void CheckWall()
        {
            RaycastHit2D wallHit = Physics2D.BoxCast(
                new Vector2(spriteRenderer.bounds.center.x + (spriteRenderer.size.x / 2) * dir, spriteRenderer.bounds.center.y)
                , new Vector2(wallDistance, spriteRenderer.bounds.size.y - wallEdgeOffset)
                , 0f
                , new Vector2(dir, 0)
                , wallDistance
                , groundLayer
            );

            if (wallHit && Mathf.RoundToInt(Vector2.Angle(wallHit.normal, Vector2.up)) == 90)
                wallInFront = true;
            else
                wallInFront = false;
        }
        public void Flip()
        {
            facingRight = !facingRight;
            dir = facingRight ? 1 : -1;
            transform.position = new Vector3(transform.position.x + (spriteWidth / 2) * dir, transform.position.y, 0);
            if (canFlip) transform.RotateAround(transform.position, transform.up, 180);
            wallInFront = false;
        }
        private void CheckSlopes()
        {
            frontHit = Physics2D.Raycast(
                new Vector2(spriteRenderer.bounds.center.x + (spriteWidth / 3) * dir, spriteRenderer.bounds.min.y + .05f)
                , -transform.up
                , slopeFrontRay
                , groundLayer
            );

            midHit = Physics2D.Raycast(
                new Vector2(spriteRenderer.bounds.center.x
                , spriteRenderer.bounds.min.y + .05f)
                , -transform.up, groundHitSlope
                , groundLayer
            );
            // Debug.DrawRay(new Vector2(spriteRenderer.bounds.center.x + spriteWidth / 3 * dir, spriteRenderer.bounds.min.y + .05f), -transform.up * slopeFrontRay * 2, Color.red);
            // Debug.DrawRay(new Vector2(spriteRenderer.bounds.center.x, spriteRenderer.bounds.min.y + .05f), -transform.up * groundHitSlope, Color.blue);
            if (frontHit && midHit)
            {
                slopeAngle = Vector2.Angle(midHit.normal, Vector2.up);
                frontAngle = Vector2.Angle(frontHit.normal, Vector2.up);
                slopePerp = Vector2.Perpendicular(frontHit.normal).normalized;

                if ((slopePerp.y < 0 && dir < 0) || (slopePerp.y > 0 && dir > 0))
                    frontAngle *= -1;

                if ((frontAngle > 0) || (frontAngle == 0 && slopeAngle != 0) || slopeAngle != 0)
                    onSlope = true;
                else
                    onSlope = false;
            }
        }
        public void SetOnGroundVelocity(float speed)
        {
            xVelocity = dir * speed * Time.deltaTime;
            rigid.velocity = (!onSlope) ? new Vector2(xVelocity, 0f) : new Vector2(-xVelocity * slopePerp.x, -xVelocity * slopePerp.y);
            if ((frontAngle == 0 && slopeAngle != 0) && (frontHit.point.y > slopeHit.point.y))
            {
                rigid.velocity.Set(xVelocity, 0);
                transform.position = new Vector3(transform.position.x, frontHit.point.y);
            }
        }
        private void OnBecameInvisible()
        {
            enemyBase.OnBecameInvisible();
            enabled = false;
        }
        private void OnBecameVisible()
        {
            enemyBase.OnBecameVisible();
            enabled = true;
        }
    }
}
