using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class BoyonIA : EnemyBase
    {
        [SerializeField] float idleTime;
        [SerializeField] Transform target;
        private Vector2 spawn, curTarget;
        private float curIdleTime;
        private void Start()
        {
            target.SetParent(null);
            CurrentSpeed = speed;
            curTarget = target.position;
            curIdleTime = idleTime;
            spawn = transform.position;
        }
        private void Update()
        {
            if (Vector2.Distance(transform.position, curTarget) > 0.005f)
            {
                transform.position = Vector2.MoveTowards(transform.position, curTarget, CurrentSpeed * Time.deltaTime);
                curIdleTime = idleTime;
            }
            else
            {
                curIdleTime -= Time.deltaTime;
                if (curIdleTime <= 0)
                {
                    curTarget = Vector2.Distance(transform.position, spawn) < 0.01f ? (Vector2)target.position : spawn;
                }
            }
        }

    }
}
