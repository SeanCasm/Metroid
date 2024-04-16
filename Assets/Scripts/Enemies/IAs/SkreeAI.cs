using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Enemies.AI
{
    public class SkreeAI : EnemyBase
    {
        [SerializeField] UnityEvent<bool> onAttack;
        [SerializeField] Transform target;
        [SerializeField] LayerMask groundLayer;
        [SerializeField] float hideSpeed = -.25f;
        private State currentState = State.Idle;
        private Vector3 hideTarget;
        private float halfHeight;
        // Start is called before the first frame update
        new void Awake()
        {
            halfHeight = GetComponent<SpriteRenderer>().size.y / 2;
            base.Awake();
        }
        private new void OnEnable()
        {
            base.OnEnable();
            pDetect.OnDetection += PlayerDetected;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= PlayerDetected;
            Destroy(target.gameObject);
        }
        private void SetHideTarget()
        {
            Vector3 direction = (target.position - transform.position).normalized;
            hideTarget = target.position + (direction * halfHeight);
        }
        private void PlayerDetected()
        {
            AdjustTarget();

            SetHideTarget();
            onAttack?.Invoke(false);
            currentState = State.Attack;
            enemyHealth.collideDamage *= 2;
            base.PlayAttackClip();
        }
        private void Update()
        {
            switch (currentState)
            {
                case State.Idle:
                    CurrentSpeed = 0;
                    break;
                case State.Attack:
                    CurrentSpeed = speed;
                    transform.position = Vector2.MoveTowards(transform.position, target.position, CurrentSpeed * Time.deltaTime);
                    if (Vector2.Distance(transform.position, target.position) <= .04f)
                    {
                        CurrentSpeed = 0;
                        currentState = State.Hide;
                        Invoke(nameof(Hide), .5f);
                    }
                    break;
                case State.Hide:
                    if (CurrentSpeed != 0)
                        transform.position = Vector2.MoveTowards(transform.position, hideTarget, CurrentSpeed * Time.deltaTime);
                    float distance = Vector2.Distance(transform.position, hideTarget);
                    if (distance <= .002f)
                        Destroy(gameObject);
                    break;
            }
        }
        void AdjustTarget()
        {
            target.SetParent(null);

            target.position = pDetect.GetPlayerTransformCenter();
            Vector3 direction = (target.position - transform.position).normalized;
            var rayHit = Physics2D.Raycast(target.position, direction, 1, groundLayer);
            target.position = rayHit.point;
        }
        private void Hide()
        {
            CurrentSpeed = hideSpeed;
        }
        private void LateUpdate()
        {
            Anim.SetBool("EnemyDetected", currentState == State.Attack);
        }
        public enum State
        {
            Idle, Attack, Hide
        }
    }
}
