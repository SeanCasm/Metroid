using System.Collections;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class SkulteraAI : Waver
    {
        [SerializeField] Collider2D hurtbox;
        private Vector3 spawnPoint, playerPosition;
        private bool flip, playerPositionLocated, isReturning;
        new void Awake()
        {
            base.Awake();
            spawnPoint = transform.position;
        }

        new void Update()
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
                    Vector2 originPoint = GetOriginPoint();
                    RaycastHit2D hit = GetRaycastHit(originPoint);
                    if (!flip && hit.collider)
                        StartFlip();
                }
            }
        }
        Vector2 GetOriginPoint()
        {
            return new Vector2(
                    hurtbox.bounds.center.x + hurtbox.bounds.extents.x * transform.right.x
                    , hurtbox.bounds.center.y
                );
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
            Flip();
        }
        void StartFlip()
        {
            Anim.SetTrigger("Flip");
            flip = true;
            CurrentSpeed = 0;
        }

        private new void FixedUpdate()
        {
            if (flip) base.SetVelocity(Vector2.zero);
            else
                base.FixedUpdate();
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
        bool IsFacingRight => transform.eulerAngles.x == 0;
        void HandleFlip(float xPosition)
        {
            if (IsFacingRight && xPosition < transform.position.x)
                StartFlip();
            else if (!IsFacingRight && xPosition > transform.position.x)
                StartFlip();
        }
        private void Flip()
        {
            transform.Rotate(new(0, 180, 0));
            base.Stop();
            Vector3 rotation = new(0, 180, 0);
            transform.Rotate(rotation);
            CurrentSpeed = speed;
            direction = transform.right;
        }
    }
}
