using MetroidDX.Events;
using MetroidDX.Player;
using UnityEngine;

namespace MetroidDX.Game.Scenario
{
    [RequireComponent(typeof(LinearInterpolation))]
    public class Liquid : GroundElement, Ix
    {
        [SerializeField] bool waves;
        [SerializeField, Range(0, .16f)] float distance = .03f;
        [SerializeField, Range(0, 10)] float time = .5f;
        private LinearInterpolation linearInerpolation;
        ISlowable[] slowableComponents;
        protected bool playerInside;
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
            RevokeSlow(slowableComponents);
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
                var playerSkin = col.GetComponentInParent<SkinSwapper>();
                if (playerSkin.IsUsingGravity)
                    return;

                ApplySlow(col.GetComponentsInParent<ISlowable>());
            }
            else if (col.CompareTag(Utilities.enemyTag))
            {
                ApplySlow(col.GetComponentsInParent<ISlowable>());
            }
        }
        protected void OnTriggerExit2D(Collider2D col)
        {
            if (col.CompareTag(Utilities.playerTag))
            {
                slowableComponents = col.GetComponentsInParent<ISlowable>();
                RevokeSlow(slowableComponents);
                playerInside = false;
            }
            else if (col.CompareTag(Utilities.enemyTag))
            {
                slowableComponents = col.GetComponentsInParent<ISlowable>();
                RevokeSlow(slowableComponents);
            }
        }
        private void PlayerUsingGravity(bool isUsing, ISlowable[] coll)
        {
            if (playerInside)
                if (isUsing)
                    RevokeSlow(coll);
                else
                    ApplySlow(coll);
        }
        protected void RevokeSlow(ISlowable[] col)
        {
            slowData.RevokeSlow(col);
        }
        protected void ApplySlow(ISlowable[] col)
        {
            slowData.ApplySlow(col);
        }

        public void InterpolationCompleted()
        {
            Vector2 initial = transform.position;
            Vector2 target = transform.position + Vector3.up * distance;
            linearInerpolation.StartTransformInterpolation(initial, target, time, StartWaves);
        }
    }
}
