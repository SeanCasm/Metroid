using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Enemy.IA
{
    public class CovidIA : EnemyBase
    {
        [SerializeField] UnityEvent<bool> onAttack;
        [SerializeField] GameObject target;
        private float currentSpeed;
        private Vector3 targetPos;
        private State currentState = State.Idle;
        // Start is called before the first frame update
        new void Awake()
        {
            targetPos = target.transform.position;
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
        }
        private void PlayerDetected()
        {
            onAttack?.Invoke(false);
            currentState = State.Attack;
            enemyHealth.collideDamage *= 2;
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Suelo") && currentState == State.Attack)
            {
                speed = 0f;
                currentState = State.Hide;
                Invoke("Hide", 1.5f);
            }
        }
        private void FixedUpdate()
        {
            if (currentState == State.Attack)
                transform.position = Vector2.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
            else if (currentState == State.Hide)
                rigid.velocity = new Vector2(0, -.1f);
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
