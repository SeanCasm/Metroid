using UnityEngine;
namespace MetroidDX.Enemies
{
    /// <summary>
    /// Detects player in 360 degrees around gameobject detector handler
    /// </summary>
    public class PlayerDetector : Detector
    {
        [SerializeField] float checkerRatio, timeout;
        [SerializeField] bool avoidGround;
        public float Timeout { get => timeout; }
        private new void Start()
        {
            base.Start();
            if (avoidGround)
                layerMask = 1 << LayerMask.NameToLayer("Player");
            else
                layerMask = (1 << LayerMask.NameToLayer("Ground")) | (1 << LayerMask.NameToLayer("Player"));
        }
        private void Update()
        {
            if (!Pause && Controller != null)
            {
                bool playerIsNear = IsPlayerNearToDetectionArea(checkerRatio);
                if (playerIsNear)
                {
                    Vector3 playerDirection = PlayerDirection(transform.position);
                    Vector3 currentPosition = transform.position;
                    var hit = Physics2D.Raycast(currentPosition, playerDirection, checkerRatio, layerMask);
                    if (hit.collider != null)
                    {
                        IsDetected = CheckForPlayerHit(hit);
                    }
                    else
                        IsDetected = false;

                    if (IsDetected)
                    {
                        base.PlayerDetectedTrigger(hit.collider);
                        Debug.DrawRay(currentPosition, playerDirection * checkerRatio, Color.green);
                    }
                    else
                    {
                        Debug.DrawRay(currentPosition, playerDirection * checkerRatio, Color.red);
                        if (Player != null)
                            OnPlayerOut();
                    }
                }
                else
                {
                    if (Player != null)
                        OnPlayerOut();
                    IsDetected = false;
                }
            }
        }
        new void OnPlayerOut()
        {
            base.OnPlayerOut();
        }
    }
}