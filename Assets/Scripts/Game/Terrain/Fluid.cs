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
        protected PlayerHealth playerH;
        protected SkinSwapper skinSwapper;
        void Start()
        {
            if (waves)
            {
                linearInerpolation = GetComponent<LinearInterpolation>();
                StartWaves();
            }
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
                ApplySlow(col.GetComponentInParent<ISlowable>());
                if (skinSwapper == null)
                    skinSwapper = col.GetComponentInParent<SkinSwapper>();
                skinSwapper.OnGravitySelected += PlayerUsingGravity;
            }
            else if (col.CompareTag("Enemy"))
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
                skinSwapper.OnGravitySelected -= PlayerUsingGravity;
            }
            else if (col.CompareTag("Enemy"))
            {
                var slowComponent = col.GetComponentInParent<ISlowable>();
                RevokeSlow(slowComponent);
            }
        }
        protected void OnDisable()
        {
            if (skinSwapper)
                skinSwapper.OnGravitySelected -= PlayerUsingGravity;
        }
        private void PlayerUsingGravity(bool isUsing, ISlowable coll)
        {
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
