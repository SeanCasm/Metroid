using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
namespace MetroidDX.Enemies.IA
{
    public class WallWalking : EnemyBase
    {
        #region Properties
        [SerializeField] int direction;
        [SerializeField] protected float floorAware, wallAware, fallAware;
        [SerializeField] protected LayerMask groundLayer;
        private Transform floorCorner, groundUnder, fallCheck;
        private Vector2 slopePerp, movementDir;
        private WalkBehaviour walkBehaviour = WalkBehaviour.OnWalk;
        private float wallAngle, slopeAngle, curSpeed, prevAngle;
        private bool wallInFront, fall;
        private bool isWalking => walkBehaviour == WalkBehaviour.OnWalk;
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
        protected new void OnDestroy()
        {
            base.OnDestroy();
            GameEvents.instance.OnMissileImpact -= ReactToMissileImpact;
            GameEvents.instance.OnCrumble -= ReactToCrumbleBlock;
        }
        protected new void Awake()
        {
            base.Awake();
            movementDir = transform.right;
            curSpeed = speed;
            floorCorner = transform.GetChild(0);
            groundUnder = transform.GetChild(transform.childCount - 2);
            fallCheck = transform.GetChild(transform.childCount - 1);
        }
        protected void Update()
        {
            if (!fall)
            {
                movementDir = transform.right;
                //Debug.DrawRay(transform.position, -transform.up * floorAware, Color.blue);
                if (!Physics2D.Raycast(floorCorner.position, -transform.up, floorAware, groundLayer) && isWalking)
                {
                    rigid.velocity = Vector2.zero;
                    walkBehaviour = WalkBehaviour.OnRotation;
                    RaycastHit2D hit2D = Physics2D.Raycast(floorCorner.position, -floorCorner.right, floorAware, groundLayer);
                    prevAngle = Vector2.Angle(hit2D.normal, Vector2.up);
                    transform.position = hit2D.point;
                    transform.Rotate(new Vector3(0, 0, -90));
                    walkBehaviour = WalkBehaviour.OnWalk;
                }
                else
                if (Physics2D.Raycast(groundUnder.position, -transform.up, floorAware, groundLayer) && isWalking)
                {
                    CheckAlign();
                    CheckWall();
                }
            }
            else
            {
                RaycastHit2D hit = Physics2D.Raycast(fallCheck.position, Vector2.down, fallAware, groundLayer);
                Debug.DrawRay(fallCheck.position, Vector2.down * fallAware, Color.red);
                transform.eulerAngles = new Vector3(0, 0, 270);
                if (hit)
                {
                    rigid.velocity = Vector2.zero;
                    fall = false;
                    transform.position = hit.point;
                    transform.eulerAngles = new Vector3(0, 0, 0);
                    curSpeed = speed;
                }
            }
        }
        protected void FixedUpdate()
        {
            rigid.velocity = curSpeed * Time.deltaTime * movementDir;
        }
        #endregion
        #region Private Methods 
        private void ReactToMissileImpact(Vector2 pos)
        {
            if (transform.eulerAngles.z != 0 && isVisible)
                Fall();
        }
        private void ReactToCrumbleBlock(Vector2 pos)
        {
            if (isVisible) Fall();
        }
        private void Fall()
        {
            fall = true;
            movementDir = Vector2.down;
            curSpeed *= 2;
        }
        private void CheckAlign()
        {
            RaycastHit2D align = Physics2D.Raycast(groundUnder.position, -transform.up, floorAware, groundLayer);
            if (align)
                SlopeInit(align);
        }
        private void SlopeInit(RaycastHit2D align)
        {
            slopeAngle = Vector2.Angle(align.normal, Vector2.up);
            slopePerp = Vector2.Perpendicular(align.normal).normalized;
            if ((slopePerp.y < 0 && direction < 0) || (slopePerp.y > 0 && direction > 0)) slopeAngle *= -1;
            transform.eulerAngles = new Vector3(0, 0, slopeAngle);
        }
        private void CheckWall()
        {
            RaycastHit2D wallHit = Physics2D.Raycast(groundUnder.position, transform.right, wallAware, groundLayer);
            if (wallHit && transform.eulerAngles.z % 90 == 0)
            {
                wallAngle = Vector2.Angle(wallHit.normal, transform.right);
                // print($"WallAngle: {wallAngle}");
                if (wallAngle % 180 == 0)
                    wallInFront = true;
            }
            else wallAngle = 0;

            if (wallInFront)
            {
                rigid.velocity = Vector2.zero;

                transform.Rotate(new Vector3(0, 0, 90), Space.Self);
                transform.position = wallHit.point;
                wallInFront = false;
            }
        }
        #endregion
    }
    public enum WalkBehaviour
    {
        OnWalk, OnRotation
    }
}
