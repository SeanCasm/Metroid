using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class ConchaIA : EnemyBase
    {
        [SerializeField] GameObject projectil;
        [SerializeField] LayerMask groundLayer;
        [SerializeField] float groundDistance = .08f, attackingTime;
        [SerializeField] Vector2 direction = Vector2.one;
        private SpriteRenderer spriteRenderer;
        new void Awake()
        {
            base.Awake();
            spriteRenderer = GetComponent<SpriteRenderer>();
            CurrentSpeed = speed;
        }
        private new void OnEnable()
        {
            base.OnEnable();
            if (detectPlayer)
                pDetect.OnDetection += Attack;
        }
        private void OnDisable()
        {
            if (detectPlayer)
                pDetect.OnDetection -= Attack;
        }
        private void Update()
        {
            RaycastHit2D r = Physics2D.BoxCast(transform.position,
                Vector2.one * groundDistance,
                0,
                transform.right,
                0,
                groundLayer
            );
            if (r.collider != null && CurrentSpeed != 0)
                ChangeDirection(r.normal);
        }
        private void Attack()
        {
            CurrentSpeed = 0;
            base.SetVelocity(Vector2.zero);
            Rigid.velocity = Vector2.zero;
            StartCoroutine(nameof(Shoot));
        }
        private IEnumerator Shoot()
        {
            float time = attackingTime;
            float angle = 0;
            yield return new WaitForSeconds(.5f);
            while (time > 0)
            {
                var p = Instantiate(projectil, transform.position, Quaternion.identity);
                p.transform.eulerAngles = new Vector3(0, 0, angle);
                p.GetComponent<Fireball>().direction = Quaternion.Euler(0, 0, angle) * Vector2.right;
                yield return new WaitForSeconds(attackingTime / 8);
                angle += 360 / 8;
                time -= attackingTime / 8;
            }
            CurrentSpeed = speed;
        }
        private void FixedUpdate()
        {
            base.SetVelocity(direction * CurrentSpeed);
        }
        private void ChangeDirection(Vector2 normal)
        {
            CurrentSpeed = 0;
            direction = Vector2.Reflect(direction, normal);
            spriteRenderer.flipX = Rigid.velocity.x < 0;
            CurrentSpeed = speed;
        }
    }
}
