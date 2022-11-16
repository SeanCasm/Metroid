using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemy.IA
{
    public class ChootIA : EnemyBase
    {
        #region Properties
        [SerializeField] GameObject bulletPrefab;
        [SerializeField] float rotationTime;
        private bool canJump, isGrounded, resting = true, attacking;

        private Transform shootpoint;
        float jumpTime = 2f;
        float currentJumpTime;
        #endregion
        #region Unity Methods
        new void Awake()
        {
            base.Awake();
            shootpoint = transform.Find("Shootpoint");
            currentJumpTime = jumpTime;
        }
        void Update()
        {
            if (pDetect.detected && !canJump && resting)
            {
                StartCoroutine(Jump());
                canJump = true; isGrounded = false;
            }
        }
        private void OnResting()
        {
            pDetect.detector.enabled = false;
            pDetect.detector.enabled = true;
            pDetect.detected = false;
            resting = false;
        }
        IEnumerator Jump()
        {
            while (currentJumpTime > 0)
            {
                rigid.velocity = new Vector2(0, speed);
                currentJumpTime -= 0.2f;
                yield return new WaitForSeconds(0.1f);
            }
            currentJumpTime = jumpTime;
            StartCoroutine(nameof(Attack));
        }
        IEnumerator Attack()
        {
            float t = rotationTime;
            attacking = true;
            StartCoroutine(Shoot());
            while (t > 0)
            {
                t -= .1f;
                transform.Rotate(new Vector3(0, 0, 15), Space.World);
                yield return new WaitForSeconds(.1f);
            }
            attacking = false;
            transform.localRotation = Quaternion.Euler(0, 0, 0);
            StartCoroutine(nameof(Descend));
        }
        IEnumerator Descend()
        {
            while (currentJumpTime > 0)
            {
                rigid.velocity = new Vector2(0, -speed / 2);
                currentJumpTime -= 0.1f;
                yield return new WaitForSeconds(0.1f);
            }
            resting = isGrounded = true;
            canJump = false;
            currentJumpTime = jumpTime;
            Invoke("StopRest", 2f);
        }
        void StopRest()
        {
            OnResting();
        }
        void LateUpdate()
        {
            anim.SetBool("Jump", canJump);
            anim.SetBool("Grounded", isGrounded);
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
                    bullet.GetComponent<Weapon>().Direction = -transform.up;
                }
                yield return new WaitForSeconds(.1f);
            }
        }
    }
}
