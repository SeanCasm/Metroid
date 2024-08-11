using UnityEngine;
namespace MetroidDX.Enemies.AI
{

    public class ScizerIA : EnemyGrounded
    {
        [SerializeField] Pool pool;
        private bool isAttacking;
        private new void OnEnable()
        {
            base.OnEnable();
            pDetect.OnDetection += SetAttack;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= SetAttack;
        }
        private void Update()
        {
            if (!isAttacking)
            {
                base.UpdateCheck();
            }
        }
        protected override void FlipStart()
        {
            isChangingDirection = true;
            CurrentSpeed = speed;
            base.FlipEnd();
        }
        private void FixedUpdate()
        {
            if (!isAttacking)
            {
                base.OnFixedUpdate();
            }
            else
                base.SetVelocity(Vector2.zero);
        }
        private void LateUpdate()
        {
            Anim.SetBool("isAttacking", isAttacking);
        }
        public void Attack()
        {
            if (pDetect.GetPlayerTransformCenter().x < transform.position.x) ThrowPrefab(1);
            else if (pDetect.GetPlayerTransformCenter().x > transform.position.x) ThrowPrefab(0);
        }
        private void ThrowPrefab(int shootPoint)
        {
            var direction = pDetect.GetPlayerDirection();
            pool.EnableShootpointNextPoolObjectByIndex(shootPoint, direction);
        }
        private void SetAttack()
        {
            isAttacking = true;
        }
        private void StopAttack()
        {
            isAttacking = pDetect.IsDetected;
        }
    }
}