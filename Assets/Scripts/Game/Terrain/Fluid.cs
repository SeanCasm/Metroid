using System.Collections;
using MetroidDX.Player;
using UnityEngine;

namespace MetroidDX.Game.Scenario
{
    public class Fluid : MonoBehaviour
    {
        [SerializeField, Range(0, 1)] float slow = 0.8f;
        [SerializeField] bool waves;
        [SerializeField, Range(0, .16f)] float distance = .03f;
        [SerializeField, Range(0, 10)] float time = .5f;
        [SerializeField] AnimationCurve curve;
        protected PlayerHealth playerH;
        protected SkinSwapper skinSwapper;
        private bool targetReached;
        void Start()
        {
            if (waves)
                StartCoroutine(nameof(StartWaves));
        }
        private IEnumerator StartWaves()
        {
            Vector2 initial = transform.position;
            Vector2 target = transform.position + Vector3.down * distance;
            float elapsedTime = 0;
            while (true)
            {
                transform.position = Vector3.Lerp(initial, target, curve.Evaluate(elapsedTime / time));

                yield return new WaitForEndOfFrame();
                elapsedTime += Time.deltaTime;
                if (elapsedTime >= time)
                {
                    elapsedTime = 0;
                    targetReached = !targetReached;
                    yield return new WaitForSeconds(.1f);
                    if (targetReached)
                        target = transform.position + Vector3.up * distance;
                    else
                        target = transform.position + Vector3.down * distance;
                    initial = transform.position;
                    transform.position = target;
                }
            }
        }
        protected void OnTriggerEnter2D(Collider2D col)
        {
            print(col);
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
            coll.RevokeSlow();
        }
        protected void ApplySlow(ISlowable col)
        {
            col.ApplySlow(slow);
        }
    }
}
