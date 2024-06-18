using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class PKSUnitAI : EnemyBase
    {
        [SerializeField] protected float distanceToAttack, timeForAcceleration;
        [SerializeField] protected float wallDistance, chasingSpeed;
        [SerializeField] protected LayerMask groundLayer;
        [SerializeField] protected AnimationCurve animationCurve;
        protected Vector3 direction, initialPoint;
        protected State currentState = State.Patrol;
        protected float PlayerDistance =>
            Vector2.Distance(transform.position, pDetect.GetPlayerTransformCenter());
        private bool isAttacking;
        float elapsedAccelerationTime, elapsedPlayerDirectionTime;
        protected new void Awake()
        {
            base.Awake();
            direction = transform.right;
            initialPoint = transform.position;
        }
        protected new void OnEnable()
        {
            pDetect.OnDetection += StartFollow;
        }
        protected void OnDisable()
        {
            pDetect.OnDetection -= StartFollow;
        }
        protected void Update()
        {
            switch (currentState)
            {
                case State.Patrol:
                    if (CurrentSpeed != speed)
                        CurrentSpeed = Accelerate(speed);

                    var hit = Physics2D.Raycast(transform.position, direction, wallDistance, groundLayer);
                    if (hit.collider != null)
                    {
                        Flip();
                    }
                    break;
                case State.Follow:

                    if (CurrentSpeed != chasingSpeed)
                        CurrentSpeed = Accelerate(chasingSpeed);

                    elapsedPlayerDirectionTime += Time.deltaTime;
                    if (elapsedPlayerDirectionTime >= .3f)
                    {
                        elapsedPlayerDirectionTime = 0;
                        direction = pDetect.PlayerDirection(transform.position);
                    }

                    if (PlayerDistance <= distanceToAttack)
                        currentState = State.Attack;
                    break;
                case State.Attack:
                    if (CurrentSpeed != 0)
                        CurrentSpeed = Accelerate(0);

                    break;
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.black;
            Gizmos.DrawWireSphere(transform.position, distanceToAttack);
        }
        private void StartFollow()
        {
            currentState = State.Follow;
            OnPlayerDetected();
        }

        void Flip()
        {
            direction *= -1;
        }
        protected virtual void OnPlayerDetected()
        {
            currentState = PlayerDistance <= distanceToAttack ? State.Attack : State.Follow;
        }
        protected virtual void FixedUpdate()
        {
            switch (currentState)
            {
                case State.Patrol:
                    base.SetVelocity(direction * CurrentSpeed);
                    break;
                case State.Attack:
                    base.SetVelocity(Vector2.zero);
                    break;
                case State.Follow:
                    base.SetVelocity(CurrentSpeed * direction);
                    break;
            }
        }
        protected void LateUpdate()
        {
            Anim.SetBool("Attack", currentState == State.Attack);
        }
        protected virtual void Animation_Attack()
        {
            isAttacking = false;
            if (PlayerDistance > distanceToAttack)
            {
                elapsedPlayerDirectionTime = 0;
                elapsedAccelerationTime = 0;
                direction = transform.right;
                currentState = State.Patrol;
            }
        }
        protected virtual void Animation_StartAttack()
        {
            isAttacking = true;
        }
        protected float Accelerate(float targetSpeed)
        {
            elapsedAccelerationTime += Time.deltaTime;
            if (elapsedAccelerationTime < timeForAcceleration)
            {
                float speed = Mathf.Lerp(CurrentSpeed, targetSpeed, animationCurve.Evaluate(elapsedAccelerationTime / timeForAcceleration));
                return speed;
            }
            else
            {
                elapsedAccelerationTime = 0;
                return 0;
            }
        }

        protected enum State
        {
            Patrol, Attack, Follow
        }
    }
}
