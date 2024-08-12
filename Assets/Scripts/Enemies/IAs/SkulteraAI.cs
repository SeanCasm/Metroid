using System;
using System.Collections;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class SkulteraAI : Waver
    {
        [SerializeField] Collider2D hurtbox;
        private Vector3 spawnPoint;
        private bool flip, playerPositionLocated, isReturning, recentlyFlipped;
        bool IsFacingRight => transform.eulerAngles.y == 0;
        Action onFlipAnimationCompleted;

        new void Awake()
        {
            base.Awake();
            direction = transform.right;
            spawnPoint = transform.position;
        }

        private new void OnEnable()
        {
            pDetect.OnDetection += OnPlayerDetected;
        }

        private void OnDisable()
        {
            pDetect.OnDetection -= OnPlayerDetected;
        }

        new void Update()
        {
            if (!isReturning && !flip && !recentlyFlipped)
            {
                Vector2 originPoint = new(hurtbox.bounds.center.x + hurtbox.bounds.extents.x * direction.x, hurtbox.bounds.center.y);
                RaycastHit2D hit = GetRaycastHit(originPoint);
                if (hit.collider)
                    StartFlip();
            }
        }

        void OnPlayerDetected()
        {
            Vector2 playerPosition = pDetect.GetPlayerTransformCenter();
            float playerX = playerPosition.x;
            bool haveToWait = HandleFlip(playerX);
            if (haveToWait)
                onFlipAnimationCompleted = Charge;
            else
                Charge();
        }

        void Charge()
        {
            CurrentSpeed = 0;
            playerPositionLocated = true;
            Invoke(nameof(AttackPlayer), 1.5f);
        }

        void AttackPlayer()
        {
            base.PlayAttackClip();
            CurrentSpeed = speed * 3f;
            direction = pDetect.PlayerDirection(transform.position);
            Invoke(nameof(BackToRegularBehaviour), 1);
        }

        void BackToRegularBehaviour()
        {
            CurrentSpeed = speed;
            Anim.SetFloat("AnimSpeed", 1);

            pDetect.Pause = pDetect.IsDetected = false;
            playerPositionLocated = false;
            onFlipAnimationCompleted = null;
        }

        void StopFlip()
        {
            Anim.SetBool("Flip", false);
            transform.Rotate(new(0, 180, 0));
            CurrentSpeed = speed;
            direction = transform.right;
            pDetect.Pause = flip = false;
            recentlyFlipped = true;
            Invoke(nameof(ResetFlipCooldown), 0.5f); // Cambia este tiempo según necesites
            onFlipAnimationCompleted?.Invoke();
            onFlipAnimationCompleted = null;
        }

        void ResetFlipCooldown()
        {
            recentlyFlipped = false;
        }

        void StartFlip()
        {
            Anim.SetBool("Flip", true);
            pDetect.Pause = flip = true;
            base.Stop();
        }

        private new void FixedUpdate()
        {
            if (playerPositionLocated)
            {
                base.SetVelocity(direction * CurrentSpeed);
            }
            else
            {
                if (flip) base.SetVelocity(Vector2.zero);
                else base.FixedUpdate();
            }
        }

        public void StartBackToSpawn()
        {
            pDetect.IsDetected = false;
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
            isReturning = false;
        }

        bool HandleFlip(float xPosition)
        {
            if (recentlyFlipped) return false; // Evita que gire inmediatamente después de un giro

            if (IsFacingRight && xPosition < transform.position.x)
            {
                StartFlip();
                return true;
            }
            else if (!IsFacingRight && xPosition > transform.position.x)
            {
                StartFlip();
                return true;
            }
            return false;
        }
    }
}
