using MetroidDX.Events;
using UnityEngine;

namespace MetroidDX.Game.Scenario
{
    [RequireComponent(typeof(LinearInterpolation))]
    public class Fluid : GroundElement, Ix
    {
        [SerializeField] bool waves;
        [SerializeField, Range(0, .16f)] float distance = .03f;
        [SerializeField, Range(0, 10)] float time = .5f;
        private LinearInterpolation linearInerpolation;
        ISlowable playerSlowable;
        protected bool playerInside;
        protected new void Start()
        {
            base.Start();
            if (waves)
            {
                linearInerpolation = GetComponent<LinearInterpolation>();
                StartWaves();
            }
        }
        protected void OnEnable()
        {
            PlayerEvents.current.OnGravitySelected += PlayerUsingGravity;
        }
        protected void OnDisable()
        {
            PlayerEvents.current.OnGravitySelected -= PlayerUsingGravity;
            RevokeSlow(playerSlowable);
        }
        private void StartWaves()
        {
            Vector2 initial = transform.position;
            Vector2 target = transform.position + Vector3.down * distance;
            linearInerpolation.StartTransformInterpolation(initial, target, time, InterpolationCompleted);
        }
        protected void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag(Utilities.playerTag))
            {
                playerInside = true;
                ApplySlow(col.GetComponentInParent<ISlowable>());
            }
            else if (col.CompareTag(Utilities.enemyTag))
            {
                ApplySlow(col.GetComponentInParent<ISlowable>());
            }
        }
        protected void OnTriggerExit2D(Collider2D col)
        {
            if (col.CompareTag(Utilities.playerTag))
            {
                playerSlowable = col.GetComponentInParent<ISlowable>();
                RevokeSlow(playerSlowable);
                playerInside = false;
            }
            else if (col.CompareTag(Utilities.enemyTag))
            {
                playerSlowable = col.GetComponentInParent<ISlowable>();
                RevokeSlow(playerSlowable);
            }
        }
        private void PlayerUsingGravity(bool isUsing, ISlowable coll)
        {
            if (playerInside)
                if (isUsing)
                    RevokeSlow(coll);
                else
                    ApplySlow(coll);
        }
        protected void RevokeSlow(ISlowable coll)
        {

            coll?.RevokeSlow(slowData);
        }
        protected void ApplySlow(ISlowable col)
        {
            col?.ApplySlow(slowData);
        }

        public void InterpolationCompleted()
        {
            Vector2 initial = transform.position;
            Vector2 target = transform.position + Vector3.up * distance;
            linearInerpolation.StartTransformInterpolation(initial, target, time, StartWaves);
        }
    }
}
