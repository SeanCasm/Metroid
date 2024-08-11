using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class WallWalker : EnemyBase<PlayerDetector>
    {
        #region Properties
        [SerializeField] protected float floorAware, wallAware, fallAware;
        [SerializeField] float rotationTime = .1f;
        [SerializeField] protected LayerMask groundLayer;
        [SerializeField] protected Transform floorCorner, groundUnder, fallCheck;
        private Vector2 movementDir;
        private WalkBehaviour walkBehaviour = WalkBehaviour.OnWalk;
        private bool isFalling;
        private bool IsWalking => walkBehaviour == WalkBehaviour.OnWalk;
        #endregion
        #region Unity Methods
        protected new void OnEnable()
        {
            base.OnEnable();
            GameEvents.instance.OnMissileImpact += ReactToMissileImpact;
            GameEvents.instance.OnCrumble += ReactToCrumbleBlock;
        }
        protected void OnDisable()
        {
            GameEvents.instance.OnMissileImpact -= ReactToMissileImpact;
            GameEvents.instance.OnCrumble -= ReactToCrumbleBlock;
        }
        protected void OnDestroy()
        {
            GameEvents.instance.OnMissileImpact -= ReactToMissileImpact;
            GameEvents.instance.OnCrumble -= ReactToCrumbleBlock;
        }
        protected new void Awake()
        {
            base.Awake();
            RaycastHit2D midHit = Physics2D.Raycast(groundUnder.position, -transform.up, .16f, groundLayer);
            transform.position = midHit.point;
            movementDir = transform.right;
            CurrentSpeed = speed;
        }
        protected void Update()
        {
            if (!isFalling)
            {
                movementDir = transform.right;
                RaycastHit2D edgeHit = Physics2D.Raycast(groundUnder.position, -transform.up, floorAware, groundLayer);
                Debug.DrawRay(groundUnder.position, -transform.up * floorAware, Color.yellow);

                if (!edgeHit.collider && IsWalking)
                {
                    walkBehaviour = WalkBehaviour.OnRotation;
                    RaycastHit2D groundHit = Physics2D.Raycast(floorCorner.position, -movementDir, floorAware, groundLayer);
                    Debug.DrawRay(floorCorner.position, -movementDir * floorAware, Color.yellow);
                    if (groundHit.collider)
                        StartCoroutine(SmoothRotation(-90, groundHit.point));
                    else
                    {
                        walkBehaviour = WalkBehaviour.OnWalk;
                        Fall();
                    }
                }
                else
                if (IsWalking && edgeHit.collider)
                {
                    RaycastHit2D groundHit = Physics2D.Raycast(groundUnder.position, -transform.up, floorAware, groundLayer);
                    if (groundHit.collider)
                    {
                        SlopeInit(groundHit);
                        CheckWall();
                    }
                }
            }
            else
            {
                float yAngle = transform.eulerAngles.y;
                RaycastHit2D hit = Physics2D.Raycast(fallCheck.position, Vector2.down, fallAware, groundLayer);
                Debug.DrawRay(fallCheck.position, Vector2.down * fallAware, Color.red);
                transform.eulerAngles = new Vector3(0, yAngle, -180);
                if (hit.collider)
                {
                    base.SetVelocity(Vector2.zero);
                    isFalling = false;
                    transform.position = hit.point;
                    transform.eulerAngles = transform.up * yAngle;
                    CurrentSpeed = speed;
                }
            }
        }
        protected void FixedUpdate()
        {
            if (IsWalking || isFalling)
                base.SetVelocity(CurrentSpeed * movementDir);
        }
        #endregion
        #region Private Methods 
        private void ReactToMissileImpact(Vector2 pos)
        {
            if (isFalling)
                return;

            if (transform.eulerAngles.z != 0 && IsVisible)
                Fall();
        }
        private void ReactToCrumbleBlock(Vector2 pos)
        {
            if (IsVisible) Fall();
        }
        private void Fall()
        {
            isFalling = true;
            movementDir = Vector2.down;
            CurrentSpeed *= 7;
        }

        private void SlopeInit(RaycastHit2D align)
        {
            float slopeAngle = Vector2.Angle(align.normal, Vector2.up);
            Vector2 slopePerp = Vector2.Perpendicular(align.normal).normalized;
            if ((slopePerp.y < 0 && transform.eulerAngles.y != 0) || (slopePerp.y > 0 && transform.eulerAngles.y == 0)) slopeAngle *= -1;
            transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, slopeAngle);
        }
        private void CheckWall()
        {
            RaycastHit2D wallHit = Physics2D.Raycast(groundUnder.position, transform.right, wallAware, groundLayer);
            Debug.DrawRay(groundUnder.position, transform.right * wallAware, Color.black);
            bool wallInFront = false;
            if (wallHit.collider && transform.eulerAngles.z % 90 == 0)
            {
                float wallAngle = Vector2.Angle(wallHit.normal, transform.right);
                if (wallAngle % 180 == 0)
                    wallInFront = true;
            }
            if (wallInFront)
            {
                walkBehaviour = WalkBehaviour.OnRotation;
                StartCoroutine(SmoothRotation(90, wallHit.point));
            }
        }
        IEnumerator SmoothRotation(float target, Vector2 positionTarget)
        {
            float speedAux = CurrentSpeed;
            CurrentSpeed = 0;
            float current = transform.eulerAngles.z;
            float elapsedTime = 0;
            target += current;
            while (elapsedTime < rotationTime)
            {
                float newZEulerAngle = Mathf.Lerp(current, target, elapsedTime / rotationTime);
                transform.eulerAngles = new Vector3(0, 0, newZEulerAngle);
                yield return new WaitForEndOfFrame();
                elapsedTime += Time.deltaTime;
            }
            transform.position = positionTarget;
            CurrentSpeed = speedAux;
            walkBehaviour = WalkBehaviour.OnWalk;
        }
        #endregion
    }
    public enum WalkBehaviour
    {
        OnWalk, OnRotation
    }
}
