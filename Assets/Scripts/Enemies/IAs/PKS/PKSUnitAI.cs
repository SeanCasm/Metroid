using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class PKSUnitAI : EnemyBase<PlayerDetector>
    {
        [SerializeField] protected float distanceToAttack, timeForAcceleration;
        [SerializeField] protected float wallDistance, chasingSpeed;
        [SerializeField] protected AnimationCurve animationCurve;
        [SerializeField] protected SpriteRenderer spriteRenderer;
        [SerializeField] GameObject ghostPrefab;
        protected Vector3 direction;
        protected State currentState = State.Patrol;
        Ghost ghost;
        protected float PlayerDistance =>
            Vector2.Distance(transform.position, pDetect.GetPlayerTransformCenter());
        float elapsedAccelerationTime;
        protected new void Awake()
        {
            base.Awake();
            direction = transform.right;
            InitGhost();
        }
        protected new void OnEnable()
        {
            pDetect.OnDetection += OnPlayerDetected;
        }
        protected void OnDisable()
        {
            pDetect.OnDetection -= OnPlayerDetected;
        }
        private void OnDestroy()
        {
            Destroy(ghost.gameObject);
        }
        protected void Update()
        {
            UpdateGhost();
        }
        void InitGhost()
        {
            ghost = Instantiate(ghostPrefab, transform.position, Quaternion.identity, null).GetComponent<Ghost>();
            ghost.Init(8);
        }
        protected virtual void OnPlayerDetected()
        {
            currentState = State.Follow;
        }
        void UpdateGhost()
        {
            if (Time.frameCount % 5 == 0)
                ghost.UpdatePosition(spriteRenderer.sprite, false, transform);
        }
        protected void LateUpdate()
        {
            Anim.SetBool("Attack", currentState == State.Attack);
        }
        protected virtual void Animation_Attack()
        {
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
