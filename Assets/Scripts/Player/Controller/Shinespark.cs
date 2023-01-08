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
        [SerializeField] PlayerController playerController;
        [SerializeField] SpeedBooster speedBooster;
        [SerializeField] CapsuleCollider2D capsule;
        [SerializeField] Rigidbody2D rb;
        [SerializeField] GameObject[] shinesparkGhost;
        [SerializeField] PlayerHealth health;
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
                        speedBooster.CancelTail();
                        CancelInvoke(nameof(AbortHyperJump));
                        Invoke(nameof(AbortHyperJump), triggerTime);
                        break;
                    case SparkSate.Prepared:
                        break;
                }
            }
        }
        private void OnEnable()
        {
            PlayerEvents.current.onResetController += AbortHyperJump;
        }
        private void OnDisable()
        {
            PlayerEvents.current.onResetController -= AbortHyperJump;
        }
        private void OnCollisionEnter2D(Collision2D col)
        {
            if (!enabled) return;
            SpeedBlock speedBlock;
            col.gameObject.TryGetComponent<SpeedBlock>(out speedBlock);
            if (col.gameObject.CompareTag("Enemy"))
            {
                EnemyHealth enemy = col.gameObject.GetComponent<EnemyHealth>();
                enemy.Take(damage);
            }
            else
            if ((col.gameObject.CompareTag("Suelo") ||
                col.gameObject.CompareTag("Crumble")) &&
                !col.gameObject.GetComponent<SpeedBlock>())
            {
                OnCollision();
                Invoke("DisableShinespark", 1.1f);
                health.Take(20);
            }
            else if (speedBlock != null)
                speedBlock.DestroyAfterCollision();
        }
        private void DisableShinespark()
        {
            DisableGhost();
            rb.gravityScale = 1;
            playerController.enabled = true;
            StopCoroutine("StartFixedUpdate");
            collision = false;
            SparkState = SparkSate.None;
            playerController.ResetState();
            playerController.RestoreValuesAfterHit();
        }
        private void OnCollision()
        {
            collision = true;
            CancelTail();
            CancelFade();
            Vector2 perp = Vector2.Perpendicular(hyperJumpDir);
            hyperJumpDir = Vector2.zero;
            rb.velocity = Vector2.zero;
            shinesparkGhost[0].SetActive(true);
            shinesparkGhost[0].GetComponent<SpriteRenderer>().sprite = spriteRenderer.sprite;
            shinesparkGhost[1].SetActive(true);
            shinesparkGhost[1].GetComponent<SpriteRenderer>().sprite = spriteRenderer.sprite;
            StartCoroutine(MovePowerGhost(perp));
            enabled = false;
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
            CancelInvoke(nameof(AbortHyperJump));
            playerController.enabled = false;
            rb.gravityScale = 0;
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            StartTail();
            StartCoroutine("StartFixedUpdate");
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
            speedBooster.CancelFade();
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
        IEnumerator StartFixedUpdate()
        {
            while (!collision)
            {
                capsule.transform.localPosition = new Vector2(0, spriteRenderer.bounds.size.y / 2);
                capsule.size = new Vector2(spriteRenderer.bounds.size.x / 2, spriteRenderer.bounds.size.y - .15f);

                rb.velocity = hyperJumpDir * shinesParkVel * Time.deltaTime;
                yield return null;
            }
        }
    }
}
