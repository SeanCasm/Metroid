using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Game
{
    public class Platform : MonoBehaviour
    {
        [SerializeField] bool isVerticalPlatform;
        [SerializeField] float speed;
        [SerializeField] LayerMask groundMask;
        private Rigidbody2D rigid;
        private Vector3 direction;
        private Vector3 Origin => transform.position + (.09f * direction);
        private float currentSpeed, distanceToPoint;
        private bool IsStopped => currentSpeed == 0;
        private bool IsMaxSpeedReached => currentSpeed >= speed;
        private bool isCloseToGround;
        private const float groundDistance = .16f * 3;
        void Start()
        {
            rigid = GetComponent<Rigidbody2D>();
            direction = isVerticalPlatform ? Vector2.up : Vector2.right;
            currentSpeed = speed;
        }

        void Update()
        {
            RaycastHit2D hit = Physics2D.Raycast(Origin, direction, groundDistance, groundMask);
#if UNITY_EDITOR
            Debug.DrawRay(Origin, direction * groundDistance, Color.red);
#endif
            if (hit.collider && !isCloseToGround)
                isCloseToGround = true;
            else if (!hit.collider)
                isCloseToGround = false;


            if (isCloseToGround && !IsStopped)
            {
                distanceToPoint = Vector2.Distance(Origin, hit.point);
                float desaceleration = distanceToPoint / groundDistance;
                currentSpeed = speed * desaceleration;
                if (currentSpeed <= .025 && currentSpeed != 0)
                {
                    currentSpeed = 0;
                    Invoke(nameof(MoveBackwards), 3);
                }
            }
        }
        void MoveBackwards()
        {
            direction *= -1;
            StartCoroutine(nameof(RecoverSpeed));
        }
        IEnumerator RecoverSpeed()
        {
            while (!IsMaxSpeedReached)
            {
                currentSpeed += .15f * Time.deltaTime;
                yield return null;
            }
            currentSpeed = speed;
        }
        void FixedUpdate()
        {
            rigid.velocity = new Vector2(direction.x * currentSpeed, direction.y * currentSpeed);
        }
    }
}
