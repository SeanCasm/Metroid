using System.Collections;
using UnityEngine;
using MetroidDX.Player;
using MetroidDX.Game.Interactable;

namespace MetroidDX.Enemies.IA
{
    public class RidleyIA : Boss
    {
        [SerializeField] BossHealth health;
        [SerializeField] Animator animHead, animNeck, animTail, animMain;
        [SerializeField] GameObject fireBall, firePoint, blackHole;
        [SerializeField] float speed = 1, idleTime = 2, movementRange = .08f;
        [SerializeField] AnimationCurve upwardsCurve;
        [SerializeField] RidleyTail ridleyTail;
        Transform player;
        State state = State.None;
        float currentSpeed, timeElapsed;
        bool movingDownwards = true, targetReached;
        bool IsIdle => state == State.Idle;
        Vector2 upwardsStartPos, movingStartPos;
        AttackPatern attackPatern = new();

        new void Start()
        {
            base.Start();
            upwardsStartPos = transform.position;
            currentSpeed = speed;
            bool agressive = Random.Range(0, 2) == 0;
            attackPatern = new(agressive);
            player = FindObjectOfType<PlayerController>().transform;
            StartCoroutine(nameof(FlyUpwards));
        }

        void Update()
        {
            Actions();
            Rotation();
        }
        private void LateUpdate()
        {
            animHead.SetBool("Attack", IsIdle && !attackPatern.isTailAttack);
            animNeck.SetBool("Attack", IsIdle && !attackPatern.isTailAttack);
            animTail.SetBool("Attack", attackPatern.isTailAttack);
        }
        void Rotation()
        {
            transform.localScale = player.position.x > transform.position.x ? new Vector3(-1, 1) : new Vector3(1, 1);
        }
        void Actions()
        {
            Vector2 targetPosition, newPos;
            switch (state)
            {
                case State.Upwards:
                    timeElapsed += Time.deltaTime;
                    targetPosition = upwardsStartPos + (Vector2.up * .16f * 6);
                    newPos = Vector2.Lerp(upwardsStartPos, targetPosition, upwardsCurve.Evaluate(timeElapsed / 2));
                    transform.position = newPos;
                    if (timeElapsed >= 1)
                    {
                        state = State.Idle;

                        movingStartPos = targetPosition;
                        timeElapsed = 0;
                        transform.position = targetPosition;
                        UpdateAttackCoroutines();
                    }
                    break;
                case State.Move:
                    targetPosition = player.position + Vector3.up * .16f * 7;
                    float distance = Vector2.Distance(transform.position, targetPosition);
                    if (distance >= .05f)
                    {
                        targetReached = false;
                        transform.position = Vector2.MoveTowards(transform.position, targetPosition, currentSpeed * Time.deltaTime);
                    }
                    else
                    {
                        targetReached = true;
                        timeElapsed = 0;
                    }
                    break;
                case State.Idle:
                    timeElapsed += Time.deltaTime;
                    Vector2 direction = Vector2.up * movementRange;
                    targetPosition = movingDownwards ? movingStartPos - direction : movingStartPos + direction;
                    newPos = Vector2.Lerp(movingStartPos, targetPosition, upwardsCurve.Evaluate(timeElapsed / 2));
                    transform.position = new(transform.position.x, newPos.y);
                    if (timeElapsed >= 1)
                    {
                        movingDownwards = !movingDownwards;
                        movingStartPos = transform.position;
                        timeElapsed = 0;
                    }
                    break;
            }

        }
        void UpdateAttackCoroutines()
        {
            attackPatern.UpdateAttack();
            if (attackPatern.isTailAttack)
                StartCoroutine(nameof(TailAttack));
            else
                StartCoroutine(nameof(FireBallAttack));
        }
        public void OnDamage()
        {
            if (health.MyHealth < health.maxHealth / 2)
            {

            }
        }
        IEnumerator FlyUpwards()
        {
            yield return new WaitForSeconds(idleTime);
            animMain.SetTrigger("Fly");
            yield return new WaitForSeconds(.45f);
            state = State.Upwards;
        }
        IEnumerator TailAttack()
        {
            state = State.Move;
            targetReached = false;
            int count = 0;
            ridleyTail.OnAttack(true);
            while (attackPatern.isTailAttack)
            {
                yield return new WaitForSeconds(2.5f);
                count++;
                if (count >= attackPatern.tailAttackAmount)
                {
                    attackPatern.UpdateAttack();
                    if (!attackPatern.isTailAttack)
                        StartCoroutine(nameof(FireBallAttack));
                    count = 0;
                }
            }
        }
        IEnumerator FireBallAttack()
        {
            int count = 0;
            state = State.Idle;
            timeElapsed = 0;
            ridleyTail.OnAttack(false);
            while (health.MyHealth > 0 && !attackPatern.isTailAttack)
            {
                Instantiate(fireBall, firePoint.transform.position, Quaternion.identity, null);
                yield return new WaitForSeconds(attackPatern.fireBallAttackRate);
                count++;
                if (count >= attackPatern.fireBalls)
                {
                    count = 0;
                    yield return new WaitForSeconds(idleTime);
                    attackPatern.UpdateAttack();
                }
                if (attackPatern.isTailAttack)
                {
                    state = State.Move;
                    StartCoroutine(nameof(TailAttack));
                    break;
                }
            }
        }
        private enum State
        {
            Upwards, Move, Idle, None
        }
        private struct AttackPatern
        {
            public bool agressive;
            public bool isTailAttack;
            public readonly int tailAttackAmount, fireBalls;
            public readonly float fireBallAttackRate;
            public readonly bool[] tailAttacks;
            private int index;
            public AttackPatern(bool agressive)
            {
                this.agressive = agressive;
                if (agressive)
                {
                    fireBallAttackRate = .45f;
                    fireBalls = 18;
                    tailAttackAmount = 4;
                }
                else
                {
                    fireBallAttackRate = .65f;
                    fireBalls = 12;
                    tailAttackAmount = 3;
                }
                tailAttacks = new bool[10];
                for (int i = 0; i < 10; i++)
                {
                    int n = Random.Range(0, 4);
                    tailAttacks[i] = n >= 0 && n <= 2;
                }
                index = 0;
                isTailAttack = tailAttacks[index];
            }
            public void UpdateAttack()
            {
                index++;
                if (index >= 10)
                    index = 0;
                isTailAttack = tailAttacks[index];
            }
        }
    }

}
