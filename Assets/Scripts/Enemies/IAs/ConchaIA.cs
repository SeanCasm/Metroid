using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Enemy;
namespace MetroidDX.Enemy.IA
{
    public class ConchaIA : EnemyBase
    {
        [SerializeField] LayerMask groundLayer;
        [SerializeField] float verticalSpeed = 23, verticalTime = 1.2f;
        [SerializeField] float groundDistance, groundInFrontDistance;
        private SpriteRenderer spriteRenderer;
        private Vector2 direction;
        private bool sleep;
        private float currentSpeed, curVerticalTime;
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
        private void AwakeCheck()
        {
            sleep = false;
        }
        // private void OnDrawGizmos()
        // {
        //     Gizmos.DrawCube(new Vector2(transform.position.x + spriteRenderer.bounds.extents.x * direction.x,
        //         transform.position.y), new Vector2(groundInFrontDistance, spriteRenderer.bounds.extents.y));
        // }
        private void FixedUpdate()
        {
            rigid.velocity = (direction * currentSpeed) + (Vector2.up * verticalSpeed) * Time.deltaTime;
        }
        private void ChangeDirection()
        {
            direction = -direction;
            transform.eulerAngles = (direction.x < 0) ? new Vector3(0, 180, 0) : new Vector3(0, 0, 0);
        }
    }
}
