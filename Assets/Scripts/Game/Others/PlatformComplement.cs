using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.Utils;
using UnityEngine;
namespace MetroidDX.Game
{
    public class PlatformComplement : MonoBehaviour
    {
        [SerializeField] bool isVerticalPlatform;
        [SerializeField] float idleTime = 3;
        [SerializeField] LayerMask groundMask;
        public Vector3 direction { get; private set; }
        private float currentSpeed, distanceToPoint, speed;
        private bool isCloseToGround;
        private bool IsStopped => currentSpeed == 0;
        private bool IsMaxSpeedReached => currentSpeed >= speed;
        private PlatformUtils platformUtils;
        private readonly float groundDistance = .16f * 3;
        private Vector3 Origin => platformUtils.SetOriginPoint(transform, direction);
        public Vector2 GetVelocity => direction * currentSpeed;

        public Vector3 Init(float speed)
        {
            this.speed = speed;
            currentSpeed = speed;
            platformUtils = new();
            direction = isVerticalPlatform ? Vector2.up : Vector2.right;
            return direction;
        }
        public void CheckUpdate()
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
                    Invoke(nameof(MoveBackwards), idleTime);
                }
            }
        }
        private void MoveBackwards()
        {
            direction *= -1;
            StartCoroutine(nameof(RecoverSpeed));
        }
        private IEnumerator RecoverSpeed()
        {
            while (!IsMaxSpeedReached)
            {
                currentSpeed += .15f * Time.deltaTime;
                yield return null;
            }
            currentSpeed = speed;
        }
    }
}
