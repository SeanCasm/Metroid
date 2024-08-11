using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Enemies
{
    /// <summary>
    /// Detects player inside and checks if is not behind ground.
    /// </summary>
    public class PlayerAreaDetector : Detector
    {
        [SerializeField] protected float checkerRatio, timeout;
        [SerializeField] bool avoidGround;
        [SerializeField] Animator animator;
        [SerializeField] Transform detector;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] UnityEvent onPlayerDetected, onPlayerOut;
        bool canCheckIfBehindGround, firstDetection;
        Quaternion rotationBeforeDetection;
        private void Update()
        {
            canCheckIfBehindGround = spriteRenderer.bounds.Contains(Controller.TransformCenter);

            if (canCheckIfBehindGround)
            {
                bool playerIsNear = IsPlayerNearToDetectionArea(checkerRatio);
                if (playerIsNear)
                {
                    Vector3 playerDirection = base.PlayerDirection(transform.position);
                    Vector3 currentPosition = transform.position;
                    var hit = Physics2D.Raycast(currentPosition, playerDirection, checkerRatio, layerMask);
                    if (hit.collider != null)
                    {
                        IsDetected = CheckForPlayerHit(hit);
                        if (IsDetected)
                        {
                            base.PlayerDetectedTrigger(hit.collider);
                            animator.enabled = false;
                            if (!firstDetection)
                            {
                                onPlayerDetected?.Invoke();
                                rotationBeforeDetection = detector.rotation;
                            }
                            detector.rotation = LookAtPlayer(playerDirection);
                            firstDetection = true;
                            Debug.DrawRay(currentPosition, playerDirection * checkerRatio, Color.green);
                        }
                        else
                        {
                            firstDetection = false;
                            Debug.DrawRay(currentPosition, playerDirection * checkerRatio, Color.red);
                            if (Player != null)
                                OnPlayerOut();
                        }
                    }
                }
            }
            else
            {
                IsDetected = firstDetection = false;
                if (Player != null)
                {
                    animator.enabled = true;
                    detector.rotation = rotationBeforeDetection;
                    onPlayerOut?.Invoke();
                    OnPlayerOut();
                }
            }
        }
        public Quaternion LookAtPlayer(Vector2 playerDirection)
        {
            float angle = Mathf.Atan2(playerDirection.y, playerDirection.x) * Mathf.Rad2Deg;
            return Quaternion.Euler(new Vector3(0, 0, angle));
        }
    }
}