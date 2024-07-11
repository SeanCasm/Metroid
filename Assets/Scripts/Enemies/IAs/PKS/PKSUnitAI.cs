using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class PKSUnitAI : EnemyBase
    {
        [SerializeField] protected float distanceToAttack, timeForAcceleration;
        [SerializeField] protected float wallDistance, chasingSpeed;
        [SerializeField] protected AnimationCurve animationCurve;
        [SerializeField] protected SpriteRenderer spriteRenderer;
        [SerializeField] GameObject ghostPrefab;
        LayerMask GroundMask => LayerMask.GetMask("Ground");
        protected Vector3 direction, initialPoint, currentPlayerDirection, currentDirection;
        protected State currentState = State.Patrol;
        Ghost ghost;
        protected float PlayerDistance =>
            Vector2.Distance(transform.position, pDetect.GetPlayerTransformCenter());
        float elapsedAccelerationTime, elapsedPlayerDirectionTime;
        protected new void Awake()
        {
            base.Awake();
            direction = transform.right;
            initialPoint = transform.position;
            InitGhost();
        }
        protected new void OnEnable()
        {
            pDetect.OnDetection += StartFollow;
        }
        protected void OnDisable()
        {
            pDetect.OnDetection -= StartFollow;
        }
        private void OnDestroy()
        {
            Destroy(ghost.gameObject);
        }
        protected void Update()
        {
            UpdateGhost();
            switch (currentState)
            {
                case State.Patrol:
                    if (CurrentSpeed != speed)
                        CurrentSpeed = Accelerate(speed);

                    var hit = Physics2D.Raycast(transform.position, direction, wallDistance, GroundMask);
                    if (hit.collider != null)
                    {
                        Flip();
                    }
                    break;
                case State.Follow:

                    if (CurrentSpeed != chasingSpeed)
                        CurrentSpeed = Accelerate(chasingSpeed);

                    elapsedPlayerDirectionTime = UpdateDirection(elapsedPlayerDirectionTime);
                    elapsedPlayerDirectionTime += Time.deltaTime;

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
        void InitGhost()
        {
            ghost = Instantiate(ghostPrefab, transform.position, Quaternion.identity, null).GetComponent<Ghost>();
            ghost.Init(8);
        }
        float UpdateDirection(float elapsedTime)
        {
            direction = Vector2.Lerp(currentDirection, currentPlayerDirection, elapsedTime / .15f);
            if (elapsedTime >= .15f)
            {
                currentDirection = direction;
                currentPlayerDirection = pDetect.PlayerDirection(transform.position);
                elapsedTime = 0;
            }
            return elapsedTime;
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

        void UpdateGhost()
        {
            if (Time.frameCount % 5 == 0)
                ghost.UpdatePosition(spriteRenderer.sprite, false, transform);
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
