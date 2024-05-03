using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class SkulteraAI : EnemyBase
    {
        [SerializeField] LayerMask groundLayer;
        [SerializeField] Collider2D hurtbox;
        private Vector3 spawnPoint, direction, playerPosition;
        private bool flip, facingRight, playerPositionLocated, isReturning;
        new void Awake()
        {
            base.Awake();
            spawnPoint = transform.position;
            facingRight = transform.right.x == Vector2.right.x;
            direction = facingRight ? Vector2.right : Vector2.left;
        }
        void Update()
        {
            if (pDetect.IsDetected)
            {
                if (!playerPositionLocated)
                    AttackPlayer();

                if (!pDetect.Pause)
                {
                    float playerX = playerPosition.x;
                    HandleFlip(playerX);

                    pDetect.Pause = true;
                }
                float distance = Vector2.Distance(transform.position, playerPosition);
                if (distance <= 0.01f)
                    ResetPlayerLocation();
            }
            else
            {
                if (!isReturning)
                {
                    playerPositionLocated = false;
                    direction = transform.right;
                    RaycastHit2D groundHit = GroundChecker();
                    if (!flip && groundHit.collider)
                        StartFlip();
                }
            }
        }
        RaycastHit2D GroundChecker()
        {
            Vector2 boxCastOrigin = new(
                    hurtbox.bounds.center.x + hurtbox.bounds.extents.x * transform.right.x
                    , hurtbox.bounds.center.y
                );
            RaycastHit2D groundHit = Physics2D.BoxCast(
                boxCastOrigin
                , new Vector2(hurtbox.bounds.size.x, .16f)
                , 0f
                , -transform.up
                , 0
                , groundLayer
            );
            return groundHit;
        }
        void AttackPlayer()
        {
            CurrentSpeed = speed * 1.5f;
            playerPosition = pDetect.GetPlayerTransformCenter();
            direction = pDetect.PlayerDirection(transform.position);
            playerPositionLocated = true;
        }
        void ResetPlayerLocation()
        {
            pDetect.IsDetected = false;
            playerPositionLocated = false;
            pDetect.Pause = false;
            playerPosition = Vector2.zero;
        }
        void StopFlip()
        {
            flip = false;
            CurrentSpeed = speed;
            Flip();
        }
        void StartFlip()
        {
            Anim.SetTrigger("Flip");
            flip = true;
            CurrentSpeed = 0;
        }

        private void FixedUpdate()
        {
            if (flip) base.SetVelocity(Vector2.zero);
            else base.SetVelocity(CurrentSpeed * direction);
        }
        public void StartBackToSpawn()
        {
            pDetect.IsDetected = false;
            pDetect.Pause = true;
            StartCoroutine(nameof(BackToSpawn));
        }
        private IEnumerator BackToSpawn()
        {
            isReturning = true;
            float distance = Vector2.Distance(transform.position, spawnPoint);
            direction = (spawnPoint - transform.position).normalized;
            HandleFlip(spawnPoint.x);
            while (distance > 0.01f)
            {
                distance = Vector2.Distance(transform.position, spawnPoint);
                yield return null;
            }
            isReturning = pDetect.Pause = false;
        }
        void HandleFlip(float xPosition)
        {
            if (facingRight && xPosition < transform.position.x)
                StartFlip();
            else if (!facingRight && xPosition > transform.position.x)
                StartFlip();
        }
        private void Flip()
        {
            facingRight = !facingRight;
            transform.Rotate(new(0, 180, 0));
        }
    }
}
