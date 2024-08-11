using System;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class Jumper : EnemyBase<PlayerDetector>
    {

        [SerializeField] protected float wallDistance;
        [SerializeField] protected float groundDistance;
        [SerializeField] protected float groundCheckWidth;
        [SerializeField] float wallEdgeOffset;
        [SerializeField] float jumpHeight = 0.16f;
        [SerializeField] float jumpDistance = 0.32f;
        [SerializeField] float jumpDuration = 1f;
        [SerializeField] protected float idleAfterJump = 3f;
        [SerializeField] protected bool facingRight = true;
        [SerializeField] LayerMask groundLayer;
        protected Collider2D hurtbox;
        protected float direction, elapsedTime;
        protected bool isGrounded = true, firstGroundTouch;
        private Vector2 startPosition;
        protected JumpState jumpState = JumpState.None;
        protected Action onFirstGroundTouching;
        protected void Start()
        {
            direction = facingRight ? 1 : -1;
            hurtbox = transform.Find("HurtBox").GetComponent<Collider2D>();
        }
        protected virtual void JumpAnimation()
        {
            startPosition = Rigid.position;
            base.PlayAttackClip();
            jumpState = JumpState.Jumping;
        }
        protected void Update()
        {
            CheckWall();
            if (pDetect.IsDetected && isGrounded && jumpState == JumpState.None)
            {
                var playerPosition = pDetect.GetPlayerTransformCenter();
                if (playerPosition.x < transform.position.x && facingRight)
                    Flip();
                else if (playerPosition.x > transform.position.x && !facingRight)
                    Flip();
            }
        }
        protected void JumpHandler()
        {
            switch (jumpState)
            {
                case JumpState.None:
                    isGrounded = CheckGround();
                    elapsedTime += Time.deltaTime;
                    if (elapsedTime >= idleAfterJump && IsVisible && isGrounded)
                        Jump();
                    break;
                case JumpState.Prepared:
                    firstGroundTouch = isGrounded = false;
                    break;
                case JumpState.Jumping:
                    firstGroundTouch = isGrounded = false;
                    PerformJump();
                    break;
                case JumpState.Falling:
                    PerformFall();
                    break;
            }
        }
        protected void LateUpdate()
        {
            Anim.SetBool("isGrounded", isGrounded && jumpState == JumpState.None);
        }
        void PerformFall()
        {
            (bool hasFloorBelow, float yPoint) = GetGroundOnFall();
            isGrounded = hasFloorBelow;
            if (hasFloorBelow)
                jumpState = JumpState.None;
        }
        void PerformJump()
        {
            if (elapsedTime == 0)
                Rigid.MovePosition(new Vector2(Rigid.position.x, Rigid.position.y + groundDistance + .2f));
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / jumpDuration;
            if (t >= 1)
            {
                t = 1;
                StopJump();
                return;
            }
            float x = Mathf.Lerp(0, jumpDistance, t);
            float y = jumpHeight * 4 * t * (1 - t);
            Rigid.MovePosition(new Vector2(startPosition.x + x * direction, startPosition.y + y));
        }
        protected virtual void Jump()
        {
            Anim.SetTrigger("Jump");
            jumpState = JumpState.Prepared;
            elapsedTime = 0;
        }
        protected virtual void StopJump()
        {
            jumpState = JumpState.Falling;
            elapsedTime = 0;
        }
        protected virtual void Flip()
        {
            facingRight = !facingRight;
            direction *= -1;
        }
        (bool, float) GetGroundOnFall()
        {
            var hit = GetGroundHit();
            return (hit.collider != null, hit.point.y);
        }
        RaycastHit2D GetGroundHit()
        {
            Vector2 hurtboxOrigin = transform.position + Vector3.one * .01f;
            float width = hurtbox.bounds.size.x + groundCheckWidth;
#if UNITY_EDITOR
            Vector2 boxSize = new(width, groundDistance);
            Debug.DrawRay(hurtboxOrigin - boxSize / 2f, Vector2.right * boxSize.x, Color.green);
            Debug.DrawRay(hurtboxOrigin + boxSize / 2f, Vector2.left * boxSize.x, Color.green);
            Debug.DrawRay(hurtboxOrigin - boxSize / 2f, Vector2.up * boxSize.y, Color.green);
            Debug.DrawRay(hurtboxOrigin + boxSize / 2f, Vector2.down * boxSize.y, Color.green);
#endif
            return Physics2D.BoxCast(
                hurtboxOrigin
                , new Vector2(width, groundDistance)
                , 0f
                , -transform.up
                , 0
                , groundLayer
            );
        }
        protected bool CheckGround()
        {
            var groundHit = GetGroundHit();
            bool isGrounded = groundHit.collider != null;
            if (isGrounded)
            {
                if (!firstGroundTouch)
                {
                    firstGroundTouch = true;
                    onFirstGroundTouching?.Invoke();
                    jumpState = JumpState.None;
                }
            }
            return isGrounded;
        }
        protected bool CheckWall()
        {
            Vector2 boxCastOrigin = new Vector2(
                hurtbox.bounds.center.x + hurtbox.bounds.extents.x * direction
                , hurtbox.bounds.center.y
            );

            RaycastHit2D wallHit = Physics2D.BoxCast(
                boxCastOrigin,
                new Vector2(wallDistance, hurtbox.bounds.size.y - wallEdgeOffset),
                0f,
                new Vector2(direction, 0),
                wallDistance,
                groundLayer
            );

            float wallAngle = Vector2.Angle(wallHit.normal, Vector2.up);
            bool wallInFront = wallHit && Mathf.RoundToInt(wallAngle) != 0 && wallHit.point.y > boxCastOrigin.y - wallDistance;
            if (wallInFront)
                if (isGrounded)
                    Flip();
                else
                    StopJump();
#if UNITY_EDITOR

            Vector2 topLeft = boxCastOrigin + new Vector2(0, (hurtbox.bounds.size.y - wallEdgeOffset) * 0.5f);
            Vector2 bottomLeft = boxCastOrigin - new Vector2(0, (hurtbox.bounds.size.y - wallEdgeOffset) * 0.5f);
            Vector2 topRight = topLeft + new Vector2(wallDistance * direction, 0);
            Vector2 bottomRight = bottomLeft + new Vector2(wallDistance * direction, 0);

            Debug.DrawRay(topLeft, topRight - topLeft, Color.red);
            Debug.DrawRay(topRight, bottomRight - topRight, Color.red);
            Debug.DrawRay(bottomRight, bottomLeft - bottomRight, Color.red);
            Debug.DrawRay(bottomLeft, topLeft - bottomLeft, Color.red);
#endif
            return wallInFront;
        }
        protected enum JumpState
        {
            Jumping, Prepared, Falling, None
        }
    }
}
