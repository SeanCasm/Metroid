using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.GameInput;
using MetroidDX.Enemies;
using MetroidDX.Game.Scenario;

namespace MetroidDX.Player
{
    public class Shinespark : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] float triggerTime = 3.5f;
        [SerializeField] float damage = 999, damageRate = .1f, shinesParkVel, minHealth;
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
        private bool isTailInvoked;
        private Vector2 hyperJumpDir;
        private bool collision;
        private CollisionType collisionType = CollisionType.None;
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
            if (sparkSate != ShinesparkState.Spark) return;
            if (other.gameObject.CompareTag("Crumble"))
            {
                other.gameObject.TryGetComponent(out SpeedBlock speedBlock);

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
            SparkState = ShinesparkState.None;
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
            SparkState = ShinesparkState.None;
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
        IEnumerator MovePowerGhost(Vector2 perp)
        {
            while (shinesparkGhost[0].activeSelf)
            {
                shinesparkGhost[0].transform.Translate(3 * Time.deltaTime * perp, Space.World);
                shinesparkGhost[1].transform.Translate(3 * Time.deltaTime * -perp, Space.World);
                yield return null;
            }
        }
        IEnumerator StartUpdate()
        {

            health.TakeByBurn(1, damageRate, burnType: BurnType.Another);
            while (!collision)
            {
                if (health.MyHealth <= minHealth)
                {
                    Stop();
                }
                bool wallInFront = groundChecker.CheckWallInFront();
                bool groundOverHead = groundChecker.groundOverHead;
                if (wallInFront || groundOverHead)
                {
                    yield return new WaitUntil(() => collisionType == CollisionType.Ground);
                    Stop();
                }
                else
                {
                    groundChecker.CheckGround(hyperJumpDir.x);

                    if (groundChecker.onSlope)
                    {
                        health.StopBurn();
                        ResetShine();
                        DisableShinespark();
                        playerController.RecoverSpeedBooster();
                        SparkState = ShinesparkState.Charged;
                        StartTail();
                        StartFade();
                    }
                }
                yield return new WaitForEndOfFrame();
            }
            health.StopBurn();

            void Stop()
            {
                health.StopBurn();
                OnCollision();
                Invoke(nameof(DisableShinespark), 1.1f);
                health.Take(impactDamage);
            }
        }
        IEnumerator StartFixedUpdate()
        {
            StartCoroutine(nameof(StartUpdate));
            while (!collision)
            {
                rb.velocity = shinesParkVel * Time.deltaTime * hyperJumpDir;
                yield return new WaitForFixedUpdate();
            }
        }
        private enum CollisionType
        {
            Ground, Speed, Enemy, None
        }
    }
    public enum ShinesparkState
    {
        Charged, Prepared, Spark, SpeedBooster, None
    }
}
