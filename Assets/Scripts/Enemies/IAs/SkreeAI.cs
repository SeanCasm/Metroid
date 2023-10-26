using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Enemies.IA
{
    public class SkreeAI : EnemyBase
    {
        [SerializeField] UnityEvent<bool> onAttack;
        [SerializeField] Transform target;
        [SerializeField] float hideSpeed = -.25f;
        private State currentState = State.Idle;
        private Vector2 direction;
        // Start is called before the first frame update
        new void Awake()
        {
            direction = transform.position - target.position;
            target.SetParent(null);
            currentSpeed = speed;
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
        private void PlayerDetected()
        {
            onAttack?.Invoke(false);
            currentState = State.Attack;
            enemyHealth.collideDamage *= 2;
        }
        private void Update()
        {
            if (currentState == State.Attack)
                if (Vector2.Distance(transform.position, target.position) <= .04f)
                {
                    currentSpeed = 0f;
                    currentState = State.Hide;
                    Invoke("Hide", 1.5f);
                }
        }
        private void FixedUpdate()
        {
            switch (currentState)
            {
                case State.Idle:
                    base.SetVelocity(Vector2.zero);
                    break;
                case State.Attack:
                    Vector2 movement = Vector2.MoveTowards(transform.position, target.position, currentSpeed * Time.deltaTime);
                    transform.position = movement;
                    break;
                case State.Hide:
                    base.SetVelocity(direction * hideSpeed);
                    break;
            }
        }
        private void Hide()
        {
            Destroy(gameObject, 1);
        }
        private void LateUpdate()
        {
            anim.SetBool("EnemyDetected", currentState == State.Attack);
        }
        public enum State
        {
            Idle, Attack, Hide
        }
    }
}
