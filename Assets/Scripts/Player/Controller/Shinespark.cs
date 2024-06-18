using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.GameInput;
using MetroidDX.Enemies;
using MetroidDX.Events;
using System;

namespace MetroidDX.Player
{
    public class Shinespark : MonoBehaviour, IBurnable
    {
        [Header("Settings")]
        [SerializeField] BurnEffect burnEffect;
        [SerializeField] float triggerTime = 3.5f;
        [SerializeField] int damage = 999;
        [SerializeField] float shinesParkVel;
        [SerializeField] int impactDamage = 20;
        [SerializeField] float fadeSpeed, invokeRate, yOffset;
        [SerializeField] int tailLenght = 4;
        [SerializeField] float slopeDistanceCheck = .04f;
        [SerializeField, Range(.01f, .4f)] float wallDistance;
        [SerializeField] Ghost ghost;
        [Header("References")]
        [SerializeField] LayerMask groundLayer;
        [SerializeField] PlayerController playerController;
        [SerializeField] Rigidbody2D rb;
        [SerializeField] ShinesparkGhost shinesparkGhost;
        [SerializeField] PlayerHealth health;
        [SerializeField] CapsuleCollider2D capsule;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] Material boostMaterial, defaultMaterial;
        [SerializeField] PlayerPowerState powerState;
        GroundCheck groundCheck = null;
        Coroutine burnCoroutine;
        private List<Ghost> tail = new();
        private bool isTailInvoked;
        private Vector2 hyperJumpDir;
        private ShinesparkState sparkSate = ShinesparkState.None;
        public bool IsCharged => sparkSate == ShinesparkState.Charged;
        public ShinesparkState SparkState
        {
            get => sparkSate;
            set
            {
                sparkSate = value;
                switch (sparkSate)
                {
                    case ShinesparkState.Spark:
                        StartShineSpark();
                        break;
                    case ShinesparkState.None:
                        powerState.currentPower = PowerState.None;
                        CancelTail();
                        DisableTail();
                        break;
                    case ShinesparkState.Charged:
                        CancelTail();
                        DisableTail();
                        CancelInvoke(nameof(AbortHyperJump));
                        Invoke(nameof(AbortHyperJump), triggerTime);
                        break;
                    case ShinesparkState.Prepared:
                        break;
                    case ShinesparkState.SpeedBooster:
                        StartTail();
                        powerState.SetSpeedBooster();
                        break;
                }
            }
        }
        private void Start()
        {
            Initialize();
        }
        private void OnDisable()
        {
            hyperJumpDir = Vector2.zero;
            isTailInvoked = false;
            GameEvents.instance.Shinespark(false);
        }

        private void StartTail()
        {
            if (!isTailInvoked)
            {
                CancelFade();
                StartFade();
                isTailInvoked = true;
                StartCoroutine(nameof(Tail));
            }
        }
        public void CancelTail()
        {
            if (isTailInvoked)
            {
                StopCoroutine(nameof(Tail));
                isTailInvoked = false;
            }
        }
        public void StartFade()
        {
            spriteRenderer.material = boostMaterial;
            spriteRenderer.material.SetFloat("_Fade", 1f);
            StartCoroutine(nameof(Fade));
        }
        public void CancelFade()
        {
            spriteRenderer.material.SetFloat("_Fade", 1f);
            spriteRenderer.material = defaultMaterial;
            StopCoroutine(nameof(Fade));
        }
        IEnumerator Fade()
        {
            while (spriteRenderer.material != defaultMaterial)
            {
                spriteRenderer.material.SetFloat("_Fade", .25f);
                yield return new WaitForSeconds(fadeSpeed);
                spriteRenderer.material.SetFloat("_Fade", 1f);
                yield return new WaitForSeconds(fadeSpeed);
            }
        }
        private IEnumerator Tail()
        {
            while (isTailInvoked)
            {
                for (int i = 0; i < tailLenght; i++)
                {
                    Ghost gg = tail[i];
                    gg.UpdatePosition(spriteRenderer.sprite, spriteRenderer.flipX, transform);
                    gg.Enable();
                    yield return new WaitForSeconds(invokeRate);
                    gg.Disable();
                }
            }
        }
        void OnTriggerEnter2D(Collider2D other)
        {
            if (sparkSate != ShinesparkState.Spark) return;

            if (other.CompareTag(Utilities.enemyTag))
            {
                EnemyHealth enemy = other.GetComponent<EnemyHealth>();
                if (!enemy.inv.shinespark)
                    enemy.Take(damage);
                else
                    DisableAfterEnemy();
            }
        }
        private void DisableAfterEnemy()
        {
            rb.velocity = Vector2.zero;
            rb.gravityScale = 1;
            playerController.enabled = true;
            StopAllCoroutines();
            SparkState = ShinesparkState.None;
            enabled = false;
        }
        private void DisableTail()
        {
            for (int i = 0; i < tailLenght; i++)
            {
                Ghost gg = tail[i];
                gg.Disable();
            }
        }
        private void DisableShinespark()
        {
            rb.gravityScale = 1;
            SparkState = ShinesparkState.None;
            playerController.AfterShinespark();
            PlayerControllerInput.instance.Enable();
            enabled = false;
        }
        private void OnCollision()
        {
            Vector2 perp = Vector2.Perpendicular(hyperJumpDir);

            var ghostUpwards = Instantiate(shinesparkGhost, transform.position, transform.rotation, null);
            ghostUpwards.Initialize(perp, spriteRenderer.sprite);
            var ghostDownwards = Instantiate(shinesparkGhost, transform.position, transform.rotation, null);
            ghostDownwards.Initialize(-perp, spriteRenderer.sprite);

            enabled = false;
        }
        private void ResetShine()
        {
            CancelTail();
            CancelFade();
            hyperJumpDir = Vector2.zero;
            rb.velocity = Vector2.zero;
        }
        private void StartShineSpark()
        {
            enabled = true;
            powerState.currentPower = PowerState.Shinespark;
            CancelInvoke(nameof(AbortHyperJump));
            playerController.enabled = false;
            PlayerControllerInput.instance.Disable();
            rb.gravityScale = 0;
            HandCannonInput.instance.SetFire(false);
            StartTail();
            ApplyBurnEffect(burnEffect, health);
            GameEvents.instance.Shinespark(true);
            StartCoroutine(nameof(StartUpdate));
            StartCoroutine(nameof(StartFixedUpdate));
        }
        public void SpeedBoosterCancel()
        {
            if (sparkSate == ShinesparkState.SpeedBooster)
            {
                SparkState = ShinesparkState.None;
                CancelFade();
                CancelTail();
            }
        }
        public void TryUpwardsShinespark(Animator animator)
        {
            if (SparkState == ShinesparkState.Prepared)
            {
                SetJumpUp();
                animator.SetTrigger("HyperJump up");
            }
        }

        public void TryAngleShinespark(bool leftLook, Animator animator)
        {
            if (SparkState == ShinesparkState.Prepared)
            {
                SetJumpAngleUp(leftLook);
                animator.SetTrigger("HyperJump LR");
            }
        }
        public void AbortHyperJump()
        {
            if (SparkState != ShinesparkState.None)
            {
                StopAllCoroutines();
                CancelFade();
                CancelTail();
                SparkState = ShinesparkState.None;
            }
        }
        public void TryHorizontalShinespark(float xInput, Animator animator)
        {
            if (SparkState == ShinesparkState.Prepared)
            {
                hyperJumpDir = new Vector2(xInput, 0);
                SparkState = ShinesparkState.Spark;
                animator.SetTrigger("HyperJump LR");
            }
        }

        private void SetJumpAngleUp(bool leftLook)
        {
            if (leftLook) hyperJumpDir = Vector2.left + Vector2.up;
            else hyperJumpDir = Vector2.one;

            SparkState = ShinesparkState.Spark;
        }
        private void SetJumpUp()
        {
            hyperJumpDir = Vector2.up;
            SparkState = ShinesparkState.Spark;
        }
        private void Initialize()
        {
            if (groundCheck != null)
                return;
            groundCheck = new(capsule, wallDistance, .02f, groundLayer);

            for (int i = 0; i < tailLenght; i++)
            {
                var gg = Instantiate(ghost, new Vector3(transform.position.x, transform.position.y + yOffset), Quaternion.identity, null);
                gg.Init();
                tail.Add(gg);
            }
            enabled = false;
        }
        bool IsOnSlope()
        {
            float centerX = capsule.bounds.center.x + capsule.bounds.extents.x * hyperJumpDir.x;
            float minY = capsule.bounds.min.y + .026f;
            Vector2 hurtboxMid = new(centerX, minY);
            RaycastHit2D middleHit = Physics2D.Raycast(hurtboxMid, transform.right, slopeDistanceCheck, groundLayer);

#if UNITY_EDITOR

            Debug.DrawRay(hurtboxMid, transform.right * slopeDistanceCheck, Color.blue);
#endif

            if (middleHit.collider)
            {
                float midGroundAngle = Vector2.SignedAngle(middleHit.normal, Vector2.up);
                midGroundAngle = Mathf.Abs(Mathf.RoundToInt(midGroundAngle));
                return midGroundAngle != 90 && midGroundAngle != 0;
            }
            return false;
        }
        IEnumerator StartUpdate()
        {
            while (true)
            {
                bool isOnSlope = IsOnSlope();
                if (isOnSlope)
                {
                    RemoveBurnEffect(burnEffect);
                    ResetShine();
                    DisableShinespark();
                    SparkState = ShinesparkState.Charged;
                    playerController.RecoverSpeedBooster();
                    StartFade();
                    break;
                }

                bool wallInFront = groundCheck.CheckWallInFront(transform.right);
                if (wallInFront)
                {
                    Stop();
                    break;
                }

                if (!health.HasEnoughtHealthForShineSpark)
                {
                    Stop();
                    break;
                }

                yield return new WaitForEndOfFrame();
            }
        }
        void Stop()
        {
            RemoveBurnEffect(burnEffect);
            OnCollision();
            ResetShine();
            health.Take(impactDamage);
            Invoke(nameof(DisableShinespark), 1f);
        }
        IEnumerator StartFixedUpdate()
        {
            while (sparkSate == ShinesparkState.Spark)
            {
                rb.velocity = hyperJumpDir * shinesParkVel;
                yield return new WaitForFixedUpdate();
            }
        }

        public void ApplyBurnEffect(BurnEffect burnEffect, PlayerHealth playerHealth)
        {
            bool isEffectApplied = playerHealth.TryApplyBurnEffect(burnEffect.type);
            if (isEffectApplied)
                burnCoroutine = StartCoroutine(BurnPlayer(burnEffect, playerHealth));
        }

        public void RemoveBurnEffect(BurnEffect burnEffect)
        {
            StopCoroutine(burnCoroutine);
        }

        public IEnumerator BurnPlayer(BurnEffect burnEffect, PlayerHealth playerHealth)
        {
            float elapsed = 0;
            while (elapsed < burnEffect.duration)
            {
                playerHealth.Burn(burnEffect.damagePerTick);
                yield return new WaitForSeconds(burnEffect.damageRate);
                elapsed += burnEffect.damageRate;
            }
        }
    }
    public enum ShinesparkState
    {
        Charged, Prepared, Spark, SpeedBooster, None
    }
}
