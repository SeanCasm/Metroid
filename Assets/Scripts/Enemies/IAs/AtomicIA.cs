using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class AtomicIA : ViolaAI
    {
        [SerializeField] protected Pool pool;
        [SerializeField] protected Transform shootPoint;

        protected Vector2 playerDirection;
        bool isChangingDirection;
        float elapsedTime;
        protected new void OnEnable()
        {
            pDetect.OnDetection += StartAttack;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= StartAttack;
        }
        protected override void Update()
        {
            if (pDetect.IsDetected)
            {
                elapsedTime += Time.deltaTime;
                if (!isChangingDirection)
                {
                    playerDirection = pDetect.PlayerDirection(transform.position);
                    isChangingDirection = true;
                }
                direction = Vector2.Lerp(direction, playerDirection, elapsedTime / .5f);
                if (elapsedTime >= .5f)
                {
                    isChangingDirection = false;
                    elapsedTime = 0;
                }
            }
            else
                base.Update();
        }
        protected virtual void Animation_Attack()
        {
            SetShootpointPosition();
            pool.EnableNextPoolObject(playerDirection);
            base.PlayAttackClip();
        }
        protected void StopAttack()
        {
            CurrentSpeed = speed;
            Anim.SetBool("Attack", false);
        }
        protected virtual void StartAttack()
        {
            CurrentSpeed = speed / 2;
            Anim.SetBool("Attack", true);
        }
        Vector2 SetShootpointPosition()
        {
            Vector3 target = pDetect.GetPlayerTransformCenter();
            Vector3 direction = target - shootPoint.position;
            shootPoint.position = transform.position + direction.normalized * .08f;

            return shootPoint.position;
        }
    }
}
