using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.IA
{
    public class CacatarIA : EnemyGrounded
    {
        [SerializeField] float cooldownTime = 2.5f;
        public GameObject bulletPrefab;
        private bool canAttack = true;
        private Transform shootPoint;
        private GameObject[] bulletArray = new GameObject[5];
        private Weapon[] bulletComponent = new Weapon[5];
        new void Awake()
        {
            base.Awake();
            shootPoint = transform.GetChild(transform.childCount - 1);
        }
        private new void OnEnable()
        {
            base.OnEnable();
            pDetect.OnDetection += PlayerDetected;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= PlayerDetected;
        }
        private void Cooldown()
        {
            canAttack = true;
            pDetect.detector.enabled = true;
        }
        private void Update()
        {
            UpdateCheck();
        }
        private void FixedUpdate()
        {
            base.OnFixedUpdate();
            rigid.velocity = velocity;
        }
        private void Move()
        {
            if (pDetect.detected)
            {
                canAttack = true;
                PlayerDetected();
            }
            else
            {
                currentSpeed = speed;
            }
        }
        private void PlayerDetected()
        {
            if (canAttack)
            {
                rigid.velocity = Vector2.zero;
                currentSpeed = 0;
                anim.SetTrigger("Attack");
                Invoke(nameof(Cooldown), cooldownTime);
                canAttack = false;
            }
        }
        public void Shoot()
        {
            base.PlayAttackClip();

            for (int i = 0; i < 5; i++)
            {
                bulletArray[i] = Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity) as GameObject;
                bulletComponent[i] = bulletArray[i].GetComponent<Weapon>();
            }
            int angle = 0;
            for (int i = 0; i < bulletComponent.Length; i++)
            {
                bulletComponent[i].direction = Quaternion.Euler(0, 0, angle) * Vector2.right;
                bulletComponent[i].transform.eulerAngles = new Vector3(0, 0, angle);
                angle += (45 * upsideDown);
            }
        }
    }
}
