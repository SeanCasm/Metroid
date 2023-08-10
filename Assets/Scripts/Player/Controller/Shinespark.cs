using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Player.Health;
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
        [SerializeField] float lifeTime;
        [SerializeField] GameObject ghost;
        [Header("References")]
        [SerializeField] PlayerController playerController;
        [SerializeField] Rigidbody2D rb;
        [SerializeField] GameObject[] shinesparkGhost;
        [SerializeField] PlayerHealth health;
        [SerializeField] GroundChecker groundChecker;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] Material boostMaterial, defaultMaterial;
        [SerializeField] PlayerPowerState powerState;
        private Queue<GameObject> tail = new();
        public bool isInvoking { get; protected set; }
        private Vector2 hyperJumpDir;
        private bool collision;
        private CollisionType collisionType = CollisionType.None;
        private SparkSate sparkSate = SparkSate.None;
        public SparkSate SparkState
        {
            get => sparkSate;
            set
            {
                sparkSate = value;
                switch (sparkSate)
                {
                    case SparkSate.Spark:
                        StartShineSpark();
                        break;
                    case SparkSate.None:
                        powerState.currentPower = PowerState.None;
                        CancelTail();
                        break;
                    case SparkSate.Charged:
                        CancelInvoke(nameof(AbortHyperJump));
                        Invoke(nameof(AbortHyperJump), triggerTime);
                        break;
                    case SparkSate.Prepared:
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
        private void OnEnable()
        {
            PlayerEvents.current.onResetController += AbortHyperJump;
        }
        private void OnDisable()
        {
            PlayerEvents.current.onResetController -= AbortHyperJump;
            hyperJumpDir = Vector2.zero;
            isInvoking = false;
        }

        public void StartTail()
        {
            if (!isInvoking)
            {
                CancelFade();
                StartFade();
                isInvoking = true;
                StartCoroutine(nameof(Tail));
            }
        }
        public void CancelTail()
        {
            if (isInvoking)
            {
                isInvoking = false;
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
                spriteRenderer.material.SetFloat("_Fade", .2f);
                yield return new WaitForSeconds(fadeSpeed);
                spriteRenderer.material.SetFloat("_Fade", 1f);
                yield return new WaitForSeconds(fadeSpeed);
            }
        }
        private IEnumerator Tail()
        {
            while (isInvoking)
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
            if (sparkSate != SparkSate.Spark) return;

            if (other.CompareTag("Enemy"))
            {
                EnemyHealth enemy = other.GetComponent<EnemyHealth>();
                if (!enemy.inv.shinespark)
                    enemy.Take(damage);
                else
                    DisableAfterEnemy();
                collisionType = CollisionType.Enemy;
            }

        }
        private void OnCollisionEnter2D(Collision2D other)
        {
            if (sparkSate != SparkSate.Spark) return;
            if (other.gameObject.CompareTag("Crumble"))
            {
                SpeedBlock speedBlock;
                other.gameObject.TryGetComponent<SpeedBlock>(out speedBlock);

                if (speedBlock != null)
                {
                    collisionType = CollisionType.Speed;
                    speedBlock.DestroyAfterCollision();
                }

            }
            else if (other.gameObject.CompareTag("Suelo"))
            {
                collisionType = CollisionType.Ground;
            }
        }

        private void DisableAfterEnemy()
        {
            DisableGhost();
            rb.velocity = Vector2.zero;
            rb.gravityScale = 1;
            playerController.enabled = true;
            StopAllCoroutines();
            SparkState = SparkSate.None;
            enabled = collision = false;
        }
        private void DisableShinespark()
        {
            DisableGhost();
            rb.gravityScale = 1;
            playerController.enabled = true;
            StopAllCoroutines();
            collision = false;
            playerController.ResetState();
            playerController.RestoreValuesAfterHit();
            SparkState = SparkSate.None;
            enabled = false;
        }
        private void OnCollision()
        {
            Vector2 perp = Vector2.Perpendicular(hyperJumpDir);
            ResetShine();
            shinesparkGhost[0].SetActive(true);
            shinesparkGhost[0].GetComponent<SpriteRenderer>().sprite = spriteRenderer.sprite;
            shinesparkGhost[1].SetActive(true);
            shinesparkGhost[1].GetComponent<SpriteRenderer>().sprite = spriteRenderer.sprite;
            StartCoroutine(MovePowerGhost(perp));
            collisionType = CollisionType.None;
            enabled = false;
        }
        private void ResetShine()
        {
            collision = true;
            CancelTail();
            CancelFade();
            hyperJumpDir = Vector2.zero;
            rb.velocity = Vector2.zero;
        }
        private void DisableGhost()
        {
            shinesparkGhost[0].SetActive(false);
            shinesparkGhost[0].transform.localPosition = Vector2.zero;
            shinesparkGhost[1].SetActive(false);
            shinesparkGhost[1].transform.localPosition = Vector2.zero;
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
            StartCoroutine(nameof(StartFixedUpdate));
        }
        public void CancelCharge()
        {
            if (SparkState != SparkSate.Charged && SparkState != SparkSate.Prepared)
            {
                CancelFade();
                CancelTail();
            }
        }
        public void TryUpShineSpark(Animator animator)
        {
            if (SparkState == SparkSate.Prepared)
            {
                SetJumpUp();
                animator.SetTrigger("HyperJump up");
            }
        }

        public void TryAngleShineSpark(bool leftLook, Animator animator)
        {
            if (SparkState == SparkSate.Prepared)
            {
                SetJumpAngleUp(leftLook);
                animator.SetTrigger("HyperJump LR");
            }
        }
        /// <summary>
        /// Disable shinespark when time to do it is over.
        /// </summary>
        private void AbortHyperJump()
        {
            if (SparkState == SparkSate.Charged || SparkState == SparkSate.Prepared)
            {
                StopAllCoroutines();
                SparkState = SparkSate.None;
            }
            CancelFade();
            CancelTail();
        }
        public void TrySetDirection(float xInput, Animator animator)
        {
            if (SparkState == SparkSate.Prepared)
            {
                hyperJumpDir = new Vector2(xInput, 0);
                SparkState = SparkSate.Spark;
                animator.SetTrigger("HyperJump LR");
            }
        }

        private void SetJumpAngleUp(bool leftLook)
        {
            if (leftLook) hyperJumpDir = Vector2.left + Vector2.up;
            else hyperJumpDir = Vector2.one;

            SparkState = SparkSate.Spark;
        }
        private void SetJumpUp()
        {
            hyperJumpDir = Vector2.up;
            SparkState = SparkSate.Spark;
        }
        IEnumerator MovePowerGhost(Vector2 perp)
        {
            while (shinesparkGhost[0].activeSelf)
            {
                shinesparkGhost[0].transform.Translate(perp * Time.deltaTime * 3, Space.World);
                shinesparkGhost[1].transform.Translate(-perp * Time.deltaTime * 3, Space.World);
                yield return null;
            }
        }
        IEnumerator StartUpdate()
        {
            float timer = 0;
            while (!collision)
            {
                bool wallInFront = groundChecker.CheckWallInFront(hyperJumpDir.x);
                bool groundOverHead = groundChecker.groundOverHead;
                if (wallInFront || groundOverHead)
                {
                    yield return new WaitUntil(() => collisionType == CollisionType.Ground);
                    OnCollision();
                    Invoke("DisableShinespark", 1.1f);
                    health.Take(impactDamage);
                }
                else
                {
                    groundChecker.CheckGround(hyperJumpDir.x, 1);

                    if (groundChecker.onSlope)
                    {
                        ResetShine();
                        DisableShinespark();
                        playerController.RecoverSpeedBooster();
                        SparkState = SparkSate.Charged;
                        StartTail();
                        StartFade();
                    }
                }
                timer += Time.deltaTime;
                if (timer >= damageRate)
                {
                    timer = 0;
                    health.ShinesparkDamage(1);
                }
                playerController.CapsulePosition();
                yield return new WaitForEndOfFrame();
            }
        }
        IEnumerator StartFixedUpdate()
        {
            StartCoroutine(nameof(StartUpdate));
            while (!collision)
            {
                rb.velocity = hyperJumpDir * shinesParkVel * Time.deltaTime;
                yield return new WaitForFixedUpdate();
            }
        }
        private enum CollisionType
        {
            Ground, Speed, Enemy, None
        }
    }
    public enum SparkSate
    {
        Charged, Prepared, Spark, None
    }
}
