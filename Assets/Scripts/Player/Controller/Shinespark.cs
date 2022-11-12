using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using MetroidDX.Player.Health;
using MetroidDX.GameInput;
using MetroidDX.Enemy;
using MetroidDX.Game.Scenario;
using MetroidDX.Events;

namespace MetroidDX.Player.Habilities
{
    public class Shinespark : SpeedBoost
    {
        [Header("Settings")]
        [SerializeField] float triggerTime = 3.5f;
        [SerializeField] float damage, shinesParkVel;
        [Header("References")]
        [SerializeField] SpeedBooster speedBooster;
        [SerializeField] CapsuleCollider2D capsule;
        [SerializeField] BoxCollider2D hurtBox;
        [SerializeField] Rigidbody2D rb;
        [SerializeField] AssetReference powerGhost;
        [SerializeField] PlayerHealth health;
        private GameObject pgClone1, pgClone2;
        private PlayerController playerController;
        private Vector2 hyperJumpDir;
        private bool collision;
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
                        break;
                    case SparkSate.Charged:
                        speedBooster.Cancel();
                        CancelInvoke(nameof(AbortHyperJump));
                        MaterialFade(true);
                        Invoke(nameof(AbortHyperJump), triggerTime);
                        break;
                    case SparkSate.Prepared:
                        break;
                }
            }
        }
        private new void Start()
        {
            spriteRenderer = GetComponentInParent<SpriteRenderer>();
            playerController = GetComponentInParent<PlayerController>();
            powerGhost.InstantiateAsync(transform).Completed += OnCompleted;
            powerGhost.InstantiateAsync(transform).Completed += OnCompleted;
        }
        private void OnEnable()
        {
            PlayerEvents.current.onResetController += AbortHyperJump;
        }
        private void OnDisable()
        {
            PlayerEvents.current.onResetController -= AbortHyperJump;
        }
        private void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Enemy"))
            {
                EnemyHealth enemy = col.GetComponent<EnemyHealth>();
                enemy.AddDamage(damage);
            }
            else
            if ((col.CompareTag("Suelo") || col.CompareTag("Crumble")) && !col.GetComponent<SpeedBlock>())
            {
                OnCollision();
                Invoke("DisableShinespark", 1.1f);
                health.AddDamage(20);
            }
        }
        private void DisableShinespark()
        {
            hurtBox.enabled = false;
            rb.gravityScale = 1;
            playerController.enabled = true;
            StopCoroutine("StartFixedUpdate");
            Cancel();
            DisableGhost();
            collision = false;
            SparkState = SparkSate.None;
            playerController.ResetState();
            playerController.RestoreValuesAfterHit();
        }
        private void OnCollision()
        {
            collision = true;
            Vector2 perp = Vector2.Perpendicular(hyperJumpDir);
            hyperJumpDir = Vector2.zero;
            rb.velocity = Vector2.zero;
            pgClone1.SetActive(true);
            pgClone2.SetActive(true);
            pgClone1.GetComponent<SpriteRenderer>().sprite = spriteRenderer.sprite;
            pgClone2.GetComponent<SpriteRenderer>().sprite = spriteRenderer.sprite;
            StartCoroutine(MovePowerGhost(perp));
        }
        private void DisableGhost()
        {
            pgClone1.SetActive(false);
            pgClone2.SetActive(false);
            pgClone1.transform.localPosition = Vector2.zero;
            pgClone2.transform.localPosition = Vector2.zero;
        }
        private void OnCompleted(AsyncOperationHandle<GameObject> obj)
        {
            if (pgClone1 == null) pgClone1 = obj.Result;
            else pgClone2 = obj.Result;
        }
        private void StartShineSpark()
        {
            CancelInvoke(nameof(AbortHyperJump));
            hurtBox.enabled = true;
            playerController.enabled = false;
            rb.gravityScale = 0;
            PlayerControllerInput.instance.Disable();
            StartTail();
            StartCoroutine("StartFixedUpdate");
        }
        private void Cancel()
        {
            CancelGhost();
            MaterialFade(false);
        }
        public void CancelGhost()
        {
            if (isInvoking)
            {
                SetSpeedOnce(false);
                isInvoking = false;
                StopCoroutine("Ghost");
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
                StopCoroutine("StartFixedUpdate");
                SparkState = SparkSate.None;
            }
            MaterialFade(false);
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
            while (pgClone1.activeSelf)
            {
                pgClone1.transform.Translate(perp * Time.deltaTime * 3, Space.World);
                pgClone2.transform.Translate(-perp * Time.deltaTime * 3, Space.World);
                yield return null;
            }
        }
        IEnumerator StartFixedUpdate()
        {
            while (!collision)
            {
                capsule.size = new Vector2(spriteRenderer.bounds.size.x - .1f, spriteRenderer.bounds.size.y - .1f);
                capsule.transform.localPosition = new Vector2(0, spriteRenderer.bounds.size.y / 2);

                hurtBox.size = new Vector2(spriteRenderer.bounds.size.x, spriteRenderer.bounds.size.y);

                rb.velocity = hyperJumpDir * shinesParkVel * Time.deltaTime;
                yield return null;
            }
        }
    }
}
