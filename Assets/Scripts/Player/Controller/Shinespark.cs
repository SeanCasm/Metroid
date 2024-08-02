using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.GameInput;
using MetroidDX.Enemies;
using MetroidDX.Events;
using System;
using UnityEngine.Events;

namespace MetroidDX.Player
{
    public class Shinespark : MonoBehaviour, IBurner
    {
        [Header("Settings")]
        [SerializeField] BurnEffect burnEffect;
        [SerializeField] float triggerTime = 3.5f;
        [SerializeField] float shinesParkVel;
        [SerializeField] int impactDamage = 20;
        [SerializeField] float fadeSpeed;
        [SerializeField] float slopeDistanceCheck = .04f;
        [SerializeField, Range(.01f, .4f)] float wallDistance;
        [SerializeField] GameObject ghostPrefab;
        [Header("References")]
        [SerializeField] LayerMask groundLayer;
        [SerializeField] PlayerController playerController;
        [SerializeField] Rigidbody2D rb;
        [SerializeField] ShinesparkGhost shinesparkGhost;
        [SerializeField] PlayerHealth health;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] Material boostMaterial, defaultMaterial;
        [SerializeField] PlayerPowerState powerState;
        [SerializeField] PlayerRunningController runningController;
        [SerializeField] GameObject impactSoundPrefab;
        [SerializeField] UnityEvent onShinesparkActivated;
        GroundCheck groundCheck = null;
        Coroutine burnCoroutine;
        Ghost ghost;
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
                        runningController.StartLoop();
                        CancelTail();
                        DisableTail();
                        CancelInvoke(nameof(AbortHyperJump));
                        Invoke(nameof(AbortHyperJump), triggerTime);
                        break;
                    case ShinesparkState.Prepared:
                        runningController.StartExecution();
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

        private void OnDestroy()
        {
            Destroy(ghost.gameObject);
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
            ghost.Enable();
            while (isTailInvoked)
            {
                ghost.UpdatePosition(spriteRenderer.sprite, spriteRenderer.flipX, transform);
                yield return null;
            }
        }
        void OnTriggerEnter2D(Collider2D other)
        {
            if (sparkSate != ShinesparkState.Spark) return;

            if (other.CompareTag(Utilities.enemyTag))
            {
                EnemyHealth enemy = other.GetComponent<EnemyHealth>();
                if (!enemy.inv.shinespark)
                    enemy.Take(999);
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
            ghost.Disable();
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
            onShinesparkActivated?.Invoke();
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
                runningController.Stop();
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
            var capsule = GetComponentInChildren<CapsuleCollider2D>();
            if (groundCheck != null)
                return;
            groundCheck = new(capsule, wallDistance, .02f, .02f, groundLayer);
            ghost = Instantiate(ghostPrefab, transform.position, Quaternion.identity, null).GetComponent<Ghost>();
            ghost.Init(5);
            enabled = false;
        }
        bool IsOnSlope()
        {
            float centerX = groundCheck.Capsule.bounds.center.x + groundCheck.Capsule.bounds.extents.x * hyperJumpDir.x;
            float minY = groundCheck.Capsule.bounds.min.y + .026f;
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
                bool hasGroundOverHead = groundCheck.HasGroundOverHead();

                if (wallInFront || hasGroundOverHead)
                {
                    Instantiate(impactSoundPrefab);
                    Stop();
                    break;
                }

                yield return new WaitForEndOfFrame();
            }
        }
        void Stop()
        {
            runningController.Stop();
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
                if (!health.stats.HasEnoughtHealthForShineSpark())
                {
                    Stop();
                    StopAllCoroutines();
                    break;
                }

            }
        }
    }
    public enum ShinesparkState
    {
        Charged, Prepared, Spark, SpeedBooster, None
    }
}
