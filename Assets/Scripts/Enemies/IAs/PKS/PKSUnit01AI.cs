using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;
namespace MetroidDX.Enemies.AI
{
    public class PKSUnit01AI : PKSUnitAI
    {
        [SerializeField] Transform[] waypoints;
        [SerializeField] Transform laser;
        private Vector2 patrolingTarget, attackTarget;
        private bool idle, attackPositionInitialized;
        private int waypointIndex;
        private new void Awake()
        {
            base.Awake();
            patrolingTarget = waypoints[0].position;
            direction = (patrolingTarget - (Vector2)transform.position).normalized;
        }
        private new void Update()
        {
            base.Update();
            switch (currentState)
            {
                case State.Patrol:
                    if (CurrentSpeed != speed && !idle)
                        CurrentSpeed = Accelerate(speed);
                    if (Vector2.Distance(transform.position, patrolingTarget) < 0.1f && !idle)
                    {
                        CurrentSpeed = 0;
                        idle = true;
                        Invoke(nameof(Move), 2);
                    }
                    break;
                case State.Follow:

                    if (Vector2.Distance(transform.position, attackTarget) < .1f)
                    {
                        if (CurrentSpeed != 0)
                            OnPlayerPositionReached();
                    }
                    break;
                case State.Attack:

                    break;
            }
        }
        void FixedUpdate()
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
        void OnPlayerPositionReached()
        {
            currentState = State.Attack;
            CurrentSpeed = 0;
        }
        protected override void OnPlayerDetected()
        {
            CancelInvoke(nameof(Move));
            base.OnPlayerDetected();
            idle = false;
            pDetect.Pause = true;
            CurrentSpeed = chasingSpeed;
            attackTarget = pDetect.Controller.TransformCenter + Vector3.up * .24f;
            direction = (attackTarget - (Vector2)transform.position).normalized;
        }
        void Move()
        {
            waypointIndex++;
            if (waypointIndex == waypoints.Length)
                waypointIndex = 0;

            idle = false;
            patrolingTarget = waypoints[waypointIndex].position;
            direction = (patrolingTarget - (Vector2)transform.position).normalized;
        }
        protected new void LateUpdate()
        {
            base.LateUpdate();
            Anim.SetBool("Idle", currentState == State.Patrol && idle);
        }
        protected override void Animation_Attack()
        {
            StartCoroutine(nameof(LaserAttack));
        }
        private IEnumerator LaserAttack()
        {
            base.PlayAttackClip();
            float elapsedTime = 0;
            laser.gameObject.SetActive(true);
            while (elapsedTime < 1)
            {
                laser.position = transform.position;
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            yield return new WaitForSeconds(1f);

            laser.gameObject.SetActive(false);

            currentState = State.Follow;
            attackPositionInitialized = false;
            CurrentSpeed = chasingSpeed;
            attackTarget = pDetect.Controller.TransformCenter + Vector3.up * .24f;
            direction = (attackTarget - (Vector2)transform.position).normalized;
        }
    }
}