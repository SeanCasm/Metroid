using MetroidDX.Events;
using MetroidDX.Player;
using UnityEngine;

namespace MetroidDX.Game.Scenario
{
    [RequireComponent(typeof(LinearInterpolation))]
    public class Fluid : MonoBehaviour, Ix
    {
        [SerializeField, Range(0, 1)] float slow = 0.8f;
        [SerializeField] bool waves;
        [SerializeField, Range(0, .16f)] float distance = .03f;
        [SerializeField, Range(0, 10)] float time = .5f;
        private LinearInterpolation linearInerpolation;
        protected SkinSwapper skinSwapper;
        bool playerInside;
        protected void Start()
        {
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
                var slowComponent = col.GetComponentInParent<ISlowable>();
                RevokeSlow(slowComponent);
                playerInside = false;
            }
            else if (col.CompareTag(Utilities.enemyTag))
            {
                var slowComponent = col.GetComponentInParent<ISlowable>();
                RevokeSlow(slowComponent);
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
            coll?.RevokeSlow();
        }
        protected void ApplySlow(ISlowable col)
        {
            col?.ApplySlow(slow);
        }

        public void InterpolationCompleted()
        {
            Vector2 initial = transform.position;
            Vector2 target = transform.position + Vector3.up * distance;
            linearInerpolation.StartTransformInterpolation(initial, target, time, StartWaves);
        }
    }
}
