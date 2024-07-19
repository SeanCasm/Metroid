using System.Collections;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class Jumper : EnemyBase
    {
        [SerializeField] LayerMask groundLayer;

        [SerializeField] protected float wallDistance;
        [SerializeField] protected float groundDistance;
        [SerializeField] protected float groundCheckWidth;
        [SerializeField] float wallEdgeOffset;
        [SerializeField] protected float jumpForce = 2f;
        [SerializeField] protected float idleAfterJump = 3f;
        [SerializeField] protected bool facingRight = true;
        protected Collider2D hurtbox;
        protected float dir, elapsedTime;
        protected bool isGrounded = true, firstGround;
        protected JumpState jumpState = JumpState.None;
        protected void Start()
        {
            dir = facingRight ? 1 : -1;
            hurtbox = transform.Find("HurtBox").GetComponent<Collider2D>();
        }
        protected virtual void JumpAnimation()
        {
            Rigid.gravityScale = 1;
            base.PlayAttackClip();
            jumpState = JumpState.Jumping;
            isGrounded = firstGround = false;
        }
        protected void Update()
        {
            if (jumpState == JumpState.Falling || jumpState == JumpState.None)
                isGrounded = CheckGround();
            else
                isGrounded = false;

            elapsedTime += Time.deltaTime;
            if (elapsedTime >= idleAfterJump && isVisible && isGrounded)
                Jump();
            if (elapsedTime >= idleAfterJump)
                elapsedTime = 0;
        }
        protected virtual void Jump()
        {

        }
        protected virtual void StopJump() => jumpState = JumpState.Falling;
        protected virtual void Flip()
        {
            facingRight = !facingRight;
            dir *= -1;
            CurrentSpeed = speed;
        }
        protected bool CheckGround()
        {
            Vector2 hurtboxOrigin = transform.position + Vector3.one * .01f;
            float width = hurtbox.bounds.size.x + groundCheckWidth;
            RaycastHit2D groundHit = Physics2D.BoxCast(
                hurtboxOrigin
                , new Vector2(width, groundDistance)
                , 0f
                , -transform.up
                , 0
                , groundLayer
            );
#if UNITY_EDITOR
            Vector2 boxSize = new(width, groundDistance);
            Debug.DrawRay(hurtboxOrigin - boxSize / 2f, Vector2.right * boxSize.x, Color.green);
            Debug.DrawRay(hurtboxOrigin + boxSize / 2f, Vector2.left * boxSize.x, Color.green);
            Debug.DrawRay(hurtboxOrigin - boxSize / 2f, Vector2.up * boxSize.y, Color.green);
            Debug.DrawRay(hurtboxOrigin + boxSize / 2f, Vector2.down * boxSize.y, Color.green);
#endif
            bool isGrounded = false;
            isGrounded = groundHit.collider != null;
            if (isGrounded)
            {
                if (!firstGround)
                {
                    transform.position = groundHit.point;
                    firstGround = true;
                    jumpState = JumpState.None;
                }
                Rigid.velocity = Vector2.zero;
                Rigid.gravityScale = 0;
            }
            return isGrounded;
        }
        protected void CheckWall()
        {
            Vector2 boxCastOrigin = new Vector2(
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

            float wallAngle = Vector2.Angle(wallHit.normal, Vector2.up);
            bool wallInFront = wallHit && Mathf.RoundToInt(wallAngle) == 90 && wallHit.point.y > boxCastOrigin.y - wallDistance;
            if (wallInFront)
            {
                CurrentSpeed = 0;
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
        protected void FixedUpdate()
        {
            if (jumpState == JumpState.Jumping)
                base.SetVelocity(new Vector2(CurrentSpeed * dir * slow, jumpForce * slow));
            else if (isGrounded && jumpState == JumpState.None)
                base.SetVelocity(Vector2.zero);
        }
        protected enum JumpState
        {
            Jumping, Falling, Prepared, None
        }
    }
}
