using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{

    public class Jumper : EnemyBase
    {
        [SerializeField] LayerMask groundLayer;

        [SerializeField] protected float wallDistance;
        [SerializeField] protected float groundDistance;
        [SerializeField] float wallEdgeOffset;
        [SerializeField] protected float jumpForce = 2f;
        [SerializeField] protected float idleAfterJump = 3f;
        [SerializeField] protected bool facingRight = true;
        protected Collider2D hurtbox;
        protected float dir;
        protected bool isGrounded = true;
        protected JumpState jumpState = JumpState.None;
        protected void Start()
        {
            dir = facingRight ? 1 : -1;
            transform.eulerAngles = facingRight ? new Vector2(0, 0) : new Vector2(0, 180);
            hurtbox = transform.Find("HurtBox").GetComponent<Collider2D>();
            StartCoroutine(nameof(Jump));
        }
        protected virtual void JumpAnimation()
        {
            Rigid.gravityScale = 1;
            jumpState = JumpState.Jumping;
        }
        protected virtual void StopJump() => jumpState = JumpState.Falling;

        protected void Flip()
        {
            facingRight = !facingRight;
            dir *= -1;
            transform.eulerAngles = facingRight ? new Vector2(0, 0) : new Vector2(0, 180);
        }
        protected void CheckGround()
        {
            Vector2 hurtboxMid = new Vector2(hurtbox.bounds.center.x, hurtbox.bounds.min.y);

            RaycastHit2D groundHit = Physics2D.BoxCast(hurtboxMid
                , new Vector2(hurtbox.bounds.size.x, groundDistance)
                , 0f
                , -transform.up
                , 0
                , groundLayer
            );
#if UNITY_EDITOR
            Vector2 boxSize = new Vector2(hurtbox.bounds.size.x, groundDistance);
            Debug.DrawRay(hurtboxMid - boxSize / 2f, Vector2.right * boxSize.x, Color.green);
            Debug.DrawRay(hurtboxMid + boxSize / 2f, Vector2.left * boxSize.x, Color.green);
            Debug.DrawRay(hurtboxMid - boxSize / 2f, Vector2.up * boxSize.y, Color.green);
            Debug.DrawRay(hurtboxMid + boxSize / 2f, Vector2.down * boxSize.y, Color.green);
#endif
            if (groundHit && groundHit.point.y <= transform.position.y)
                isGrounded = groundHit.collider != null;
            if (isGrounded)
            {
                Rigid.velocity = Vector2.zero;
                Rigid.gravityScale = 0;
            }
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
                Flip();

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
        protected virtual IEnumerator Jump()
        {
            yield return new WaitForSeconds(idleAfterJump);
            while (true)
            {
                if (isGrounded && !pDetect.IsDetected && base.isVisible)
                {
                    jumpState = JumpState.Prepared;
                    isGrounded = false;
                    Anim.SetTrigger("Jump");
                }
                yield return new WaitForSeconds(idleAfterJump);
            }
        }
        protected enum JumpState
        {
            Jumping, Falling, Prepared, None
        }
    }
}
