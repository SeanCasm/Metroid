using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class ChootIA : EnemyBase
    {
        #region Properties
        [SerializeField] GameObject bulletPrefab;
        [SerializeField] float rotationTime, groundDistance;
        [SerializeField] LayerMask groundLayer;
        private bool canJump, resting = false, attacking;
        private SpriteRenderer spriteRenderer;
        private Transform shootpoint;
        float jumpTime = 2f;
        float currentJumpTime;
        private bool groundOverHead => Physics2D.Raycast(spriteRenderer.bounds.max, Vector2.up, groundDistance, groundLayer);
        private bool groundUnder => Physics2D.Raycast(spriteRenderer.bounds.min, Vector2.down, groundDistance, groundLayer);
        #endregion
        #region Unity Methods
        new void Awake()
        {
            base.Awake();
            spriteRenderer = GetComponent<SpriteRenderer>();
            shootpoint = transform.Find("Shootpoint");
            currentJumpTime = jumpTime;
        }
        void Update()
        {
            if (pDetect.Detected && !canJump && !resting && !enemyHealth.freezed)
            {
                StartCoroutine(Jump());
                canJump = true;
            }
        }
        private void OnResting()
        {
            pDetect.detector.enabled = false;
            pDetect.detector.enabled = true;
            pDetect.Detected = false;
            resting = false;
        }
        IEnumerator Jump()
        {
            while (currentJumpTime > 0 && !groundOverHead)
            {
                base.SetVelocity(new Vector2(0, speed));
                currentJumpTime -= 0.2f;
                yield return new WaitForSeconds(0.1f);
                yield return new WaitWhile(() => enemyHealth.freezed);
            }
            base.SetVelocity(Vector2.zero);
            currentJumpTime = jumpTime;
            StartCoroutine(nameof(Attack));
        }
        IEnumerator Attack()
        {
            float t = 0;
            attacking = true;
            StartCoroutine(Shoot());
            while (t < rotationTime)
            {
                t += Time.deltaTime;
                transform.RotateAround(transform.position, transform.forward, 15);
                yield return new WaitForFixedUpdate();
                yield return new WaitWhile(() => enemyHealth.freezed);
            }
            attacking = false;
            transform.localRotation = Quaternion.Euler(0, 0, 0);
            StartCoroutine(nameof(Descend));
        }
        IEnumerator Descend()
        {
            while (!groundUnder)
            {
                base.SetVelocity(new Vector2(0, -speed / 2));
                yield return new WaitForSeconds(0.1f);
                yield return new WaitWhile(() => enemyHealth.freezed);
            }
            resting = true;
            canJump = false;
            Invoke("StopRest", 2f);
        }
        void StopRest()
        {
            OnResting();
        }
        void LateUpdate()
        {
            anim.SetBool("Jump", canJump);
            anim.SetBool("Grounded", groundUnder);
        }
        #endregion
        IEnumerator Shoot()
        {
            while (attacking)
            {
                int i = Random.Range(0, 3);
                if (i == 0)
                {
                    GameObject bullet = Instantiate(bulletPrefab, shootpoint.position, transform.rotation);
                    bullet.GetComponent<Weapon>().direction = -transform.up;
                }
                yield return new WaitForSeconds(.1f);
                yield return new WaitWhile(() => enemyHealth.freezed);
            }
        }
    }
}
