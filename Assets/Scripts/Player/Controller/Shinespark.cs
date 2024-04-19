using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.GameInput;
using MetroidDX.Enemies;
using MetroidDX.Game.Scenario;
using MetroidDX.Events;

namespace MetroidDX.Player
{
    public class Shinespark : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] float triggerTime = 3.5f;
        [SerializeField] float damage = 999, damageRate = .1f, shinesParkVel;
        [SerializeField] int impactDamage = 20;
        [SerializeField] float fadeSpeed, invokeRate, yOffset;
        [SerializeField] float tailLenght = 4F;
        [SerializeField] float lifeTime, slopeDistanceCheck = .04f;
        [SerializeField] GameObject ghost;
        [Header("References")]
        [SerializeField] LayerMask groundLayer;
        [SerializeField] PlayerController playerController;
        [SerializeField] Rigidbody2D rb;
        [SerializeField] GameObject shinesparkGhost;
        [SerializeField] PlayerHealth health;
        [SerializeField] CapsuleCollider2D capsule;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] Material boostMaterial, defaultMaterial;
        [SerializeField] PlayerPowerState powerState;
        private Queue<GameObject> tail = new();
        private Queue<SpeedBlock> speedBlocks = new();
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
                        break;
                    case ShinesparkState.Charged:
                        StartTail();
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

        protected void Start()
        {
            for (int i = 0; i < tailLenght; i++)
            {
                GameObject gg = Instantiate(ghost, new Vector3(transform.position.x, transform.position.y + yOffset), Quaternion.identity, null);
                tail.Enqueue(gg);
                gg.GetComponent<Ghost>().Init(lifeTime, tail, playerController.transform);
            }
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
                yield return new WaitUntil(() => tail.Count > 0);
                GameObject gg = tail.Dequeue();
                gg.transform.eulerAngles = transform.parent.eulerAngles;
                Ghost g = gg.GetComponent<Ghost>();
                yield return new WaitForEndOfFrame();
                g.SetSprite(spriteRenderer.sprite, spriteRenderer.flipX);
                yield return new WaitForSeconds(invokeRate);
                g.Enable();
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
        void OnCollisionEnter2D(Collision2D other)
        {
            if (sparkSate != ShinesparkState.Spark) return;

            if (other.gameObject.CompareTag(Utilities.groundTag))
            {
                bool block = other.gameObject.TryGetComponent(out SpeedBlock speedBlock);
                if (!block)
                    Stop();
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
        private void DisableShinespark()
        {
            rb.gravityScale = 1;
            playerController.enabled = true;
            StopAllCoroutines();
            playerController.ResetState();
            playerController.RestoreValuesAfterHit();
            SparkState = ShinesparkState.None;
            enabled = false;
        }
        private void OnCollision()
        {
            Vector2 perp = Vector2.Perpendicular(hyperJumpDir);
            ResetShine();

            var ghostUpwards = Instantiate(shinesparkGhost, transform.position, transform.rotation, null);
            ghostUpwards.GetComponent<ShinesparkGhost>().Initialize(perp, spriteRenderer.sprite);
            var ghostDownwards = Instantiate(shinesparkGhost, transform.position, transform.rotation, null);
            ghostDownwards.GetComponent<ShinesparkGhost>().Initialize(-perp, spriteRenderer.sprite);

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
            rb.gravityScale = 0;
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.SetFire(false);
            StartTail();
            health.TakeByBurn(1, damageRate, burnType: BurnType.Another);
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
        public void TryUpShineSpark(Animator animator)
        {
            if (SparkState == ShinesparkState.Prepared)
            {
                SetJumpUp();
                animator.SetTrigger("HyperJump up");
            }
        }

        public void TryAngleShineSpark(bool leftLook, Animator animator)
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
        public void TrySetDirection(float xInput, Animator animator)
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
        IEnumerator StartUpdate()
        {
            while (health.HasEnoughtHealthForShineSpark)
            {
                bool isOnSlope = IsOnSlope();
                if (isOnSlope)
                {
                    health.StopBurn();
                    ResetShine();
                    DisableShinespark();
                    playerController.RecoverSpeedBooster();
                    SparkState = ShinesparkState.Charged;
                    StartFade();
                    break;
                }
                yield return new WaitForEndOfFrame();
            }
            Stop();
        }
        void Stop()
        {
            health.StopBurn();
            OnCollision();
            Invoke(nameof(DisableShinespark), 1.1f);
            health.Take(impactDamage);
        }
        bool IsOnSlope()
        {
            float centerX = capsule.bounds.center.x;
            float minY = capsule.bounds.min.y + .026f;
            Vector2 hurtboxMid = new(centerX, minY);
            RaycastHit2D middleHit = Physics2D.Raycast(hurtboxMid, -transform.up, slopeDistanceCheck, groundLayer);
            if (middleHit)
            {
                float midGroundAngle = Vector2.SignedAngle(middleHit.normal, Vector2.up);
                Vector2 slopePerp = Vector2.Perpendicular(middleHit.normal).normalized;
                if (slopePerp.y * hyperJumpDir.x < 0)
                    midGroundAngle *= -1;

                midGroundAngle = Mathf.RoundToInt(midGroundAngle);

                return midGroundAngle != 0;
            }
            return false;
        }
        IEnumerator StartFixedUpdate()
        {
            while (sparkSate == ShinesparkState.Spark)
            {
                rb.velocity = shinesParkVel * hyperJumpDir;
                yield return new WaitForFixedUpdate();
            }
        }
    }
    public enum ShinesparkState
    {
        Charged, Prepared, Spark, SpeedBooster, None
    }
}
