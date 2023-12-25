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
            if (col.CompareTag("Player"))
            {
                ApplySlow(col);
                if (skinSwapper == null)
                    skinSwapper = col.GetComponentInParent<SkinSwapper>();
                skinSwapper.OnGravitySelected += PlayerUsingGravity;
            }
            else if (col.CompareTag("Enemy"))
            {
                ApplySlow(col);
            }
        }
        protected void OnTriggerExit2D(Collider2D col)
        {
            if (col.CompareTag("Player"))
            {
                RevokeSlow(col);
                skinSwapper.OnGravitySelected -= PlayerUsingGravity;
            }
            else if (col.CompareTag("Enemy"))
            {
                RevokeSlow(col);
            }
        }
        protected void OnDisable()
        {
            if (skinSwapper)
                skinSwapper.OnGravitySelected -= PlayerUsingGravity;
        }
        private void PlayerUsingGravity(bool isUsing, Collider2D coll)
        {
            if (isUsing)
                RevokeSlow(coll);
            else
                ApplySlow(coll);
        }
        protected void RevokeSlow(Collider2D col)
        {
            col.GetComponentInParent<ISlowable>().RevokeSlow();
        }
        protected void ApplySlow(Collider2D col)
        {
            col.GetComponentInParent<ISlowable>().ApplySlow(slow);
        }
    }
}
