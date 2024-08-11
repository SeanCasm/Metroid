using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class BoyonIA : EnemyBase<PlayerDetector>
    {
        [SerializeField] float idleTime;
        [SerializeField] Vector2 targetDistance;
        [SerializeField] AnimationCurve animationCurve;
        private Vector2 pointA, pointB;
        private float curIdleTime, elapsedTime;
        private void Start()
        {
            CurrentSpeed = speed;
            pointB = (Vector2)transform.position + targetDistance;
            curIdleTime = idleTime;
            pointA = transform.position;
        }
        private void Update()
        {
            if (Vector2.Distance(transform.position, pointB) > 0.005f)
            {
                transform.position = Vector2.Lerp(pointA, pointB, animationCurve.Evaluate(elapsedTime / .3f));
                curIdleTime = idleTime;
                elapsedTime += Time.deltaTime;
            }
            else
            {
                curIdleTime -= Time.deltaTime;
                if (curIdleTime <= 0)
                {
                    elapsedTime = 0;
                    (pointA, pointB) = (pointB, pointA);
                }
            }
        }

    }
}
