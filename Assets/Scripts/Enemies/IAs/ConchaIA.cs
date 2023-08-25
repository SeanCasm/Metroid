using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.IA
{
    public class ConchaIA : EnemyBase
    {
        [SerializeField] GameObject projectil;
        [SerializeField] LayerMask groundLayer;
        [SerializeField] float verticalSpeed = 23, verticalTime = 1.2f;
        [SerializeField] float groundDistance, groundInFrontDistance, attackingTime;
        [SerializeField] PlayerDetector pDetector;
        private SpriteRenderer spriteRenderer;
        private Vector2 direction;
        private bool sleep;
        private float curVerticalTime, curVerticalSpeed;
        private bool groundOverHead => Physics2D.Raycast(spriteRenderer.bounds.max, Vector2.up, groundDistance, groundLayer);
        private bool groundUnder => Physics2D.Raycast(spriteRenderer.bounds.min, Vector2.down, groundDistance, groundLayer);
        new void Awake()
        {
            base.Awake();
            spriteRenderer = GetComponent<SpriteRenderer>();
            direction = Random.Range(0, 2) == 1 ? Vector2.left : Vector2.right;
            ChangeDirection();
            currentSpeed = speed;
            curVerticalTime = verticalTime;
            curVerticalSpeed = verticalSpeed;
        }
        private new void OnEnable()
        {
            base.OnEnable();
            if (detectPlayer)
                pDetector.OnDetection += Attack;
        }
        private void OnDisable()
        {
            if (detectPlayer)
                pDetector.OnDetection -= Attack;
        }
        private void Update()
        {
            curVerticalTime -= Time.deltaTime;
            RaycastHit2D r = Physics2D.BoxCast(
                new Vector2(transform.position.x + spriteRenderer.bounds.extents.x * direction.x,
                transform.position.y),
                new Vector2(groundInFrontDistance, spriteRenderer.bounds.extents.y),
                0,
                transform.right,
                0,
                groundLayer
            );
            if (r && !sleep)
            {
                ChangeDirection();
                sleep = true;
                Invoke(nameof(AwakeCheck), .5f);
            }
            if (curVerticalTime <= 0)
            {
                verticalSpeed = -verticalSpeed;
                curVerticalTime = verticalTime;
            }
            if (groundOverHead)
            {
                verticalSpeed = -verticalSpeed;
                curVerticalTime = verticalTime;
            }
            if (groundUnder)
            {
                verticalSpeed = Mathf.Abs(verticalSpeed);
                curVerticalTime = verticalTime;
            }
        }
        private void Attack()
        {
            curVerticalSpeed = currentSpeed = 0;
            base.SetVelocity(Vector2.zero);
            rigid.velocity = Vector2.zero;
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
            currentSpeed = speed;
            curVerticalSpeed = verticalSpeed;
        }
        private void AwakeCheck() => sleep = false;
        private void FixedUpdate()
        {
            base.SetVelocity((direction * currentSpeed) + (Vector2.up * curVerticalSpeed));
        }
        private void ChangeDirection()
        {
            direction = -direction;
            transform.eulerAngles = (direction.x < 0) ? new Vector3(0, 180, 0) : new Vector3(0, 0, 0);
        }
    }
}
