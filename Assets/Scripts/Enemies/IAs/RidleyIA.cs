using System.Collections;
using UnityEngine;
using MetroidDX.Game.Interactable;

namespace MetroidDX.Enemies.AI
{
    public class RidleyIA : Boss
    {
        [SerializeField] BossHealth health;
        [SerializeField] Animator animHead, animNeck, animTail, animMain;
        [SerializeField] GameObject fireBall, firePoint, blackHole;
        [SerializeField] Transform fireballAttackTransform, fireballAttackTransform2;
        [SerializeField] float speed = 1, idleTime = 2;
        [SerializeField] AnimationCurve upwardsCurve;
        [SerializeField] RidleyTail ridleyTail;
        [SerializeField] WallAheadChecker wallAheadChecker;
        Transform player;
        State state = State.None;
        float currentSpeed, timeElapsed;
        bool targetReached;
        bool IsIdle => state == State.FireballAttack;
        Vector2 upwardsStartPos, movingStartPos, targetPosition;
        AttackPatern attackPatern = new();

        new void Start()
        {
            base.Start();
            upwardsStartPos = transform.position;
            currentSpeed = speed;
            bool agressive = Random.Range(0, 2) == 0;
            attackPatern = new(agressive);
            player = GameEssentials.current.playerController.transform;
            StartCoroutine(nameof(FlyUpwards));
        }

        void Update()
        {
            Actions();
            var wallInfo = wallAheadChecker.Check(-transform.localScale);
            Rotation();

            if (wallInfo.wallAhead && !attackPatern.isTailAttack)
            {
                GoBack();
            }
        }
        private void LateUpdate()
        {
            animHead.SetBool("Attack", IsIdle && !attackPatern.isTailAttack);
            animNeck.SetBool("Attack", IsIdle && !attackPatern.isTailAttack);
            animTail.SetBool("Attack", attackPatern.isTailAttack);
        }
        void GoBack()
        {
            if (currentSpeed != 0)
            {
                StartCoroutine(nameof(MoveToFireballAttackPosition));
            }
            currentSpeed = 0;
        }
        void Rotation()
        {
            transform.localScale = player.position.x > transform.position.x ? new Vector3(-1, 1) : new Vector3(1, 1);
        }
        void Actions()
        {
            Vector2 newPos;
            switch (state)
            {
                case State.Upwards:
                    timeElapsed += Time.deltaTime;
                    targetPosition = upwardsStartPos + (.16f * 6 * Vector2.up);
                    newPos = Vector2.Lerp(upwardsStartPos, targetPosition, upwardsCurve.Evaluate(timeElapsed / 1));
                    transform.position = newPos;
                    if (timeElapsed >= 1)
                    {
                        movingStartPos = targetPosition;
                        timeElapsed = 0;
                        transform.position = targetPosition;
                        UpdateAttackCoroutines();
                    }
                    break;
                case State.TailAttack:
                    targetPosition = player.position + .16f * 6 * Vector3.up;
                    transform.position = Vector2.MoveTowards(transform.position, targetPosition, currentSpeed * Time.deltaTime);
                    float distance = Vector2.Distance(transform.position, targetPosition);
                    if (distance <= .5f || currentSpeed <= speed / 2 && !targetReached)
                    {
                        targetReached = true;
                        currentSpeed = 0;
                        StartCoroutine(nameof(WaitBeforeFollowPlayer));
                    }
                    break;
                case State.FireballAttack:
                    break;
            }
        }
        IEnumerator MoveToFireballAttackPosition()
        {
            float currentSpeedAux = currentSpeed;
            float distanceToPoint = Vector2.Distance(transform.position, fireballAttackTransform.position);
            float distanceToPoint_2 = Vector2.Distance(transform.position, fireballAttackTransform2.position);
            Vector2 target = distanceToPoint <= distanceToPoint_2
            ? fireballAttackTransform.position
            : fireballAttackTransform2.position;
            float distanceToTarget;
            do
            {
                transform.position = Vector2.MoveTowards(transform.position, target, currentSpeedAux * Time.deltaTime);
                distanceToTarget = Vector2.Distance(transform.position, target);
                yield return null;
            } while (distanceToTarget >= .08f);

        }
        IEnumerator WaitBeforeFollowPlayer()
        {
            yield return new WaitForSeconds(2f);
            targetReached = false;
            float timeElapsed = 0;
            currentSpeed = 0;
            while (currentSpeed < speed)
            {
                currentSpeed = Mathf.Lerp(0, speed, timeElapsed / 1);
                timeElapsed += Time.deltaTime;
            }
            currentSpeed = speed;
        }
        void UpdateAttackCoroutines()
        {
            attackPatern.UpdateAttack();
            if (attackPatern.isTailAttack)
                StartCoroutine(nameof(TailAttack));
            else
                StartCoroutine(nameof(FireBallAttack));
        }
        public override void OnDeath()
        {
            currentSpeed = 0;
            enabled = false;
            animTail.enabled = false;
            animHead.SetBool("Attack", true);
            animNeck.SetBool("Attack", true);
            base.OnDeath();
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
            state = State.TailAttack;
            targetReached = false;
            int count = 0;
            ridleyTail.OnAttack(true);
            while (attackPatern.isTailAttack)
            {
                yield return new WaitForSeconds(3f);
                count++;
                if (count >= attackPatern.tailAttackAmount)
                {
                    attackPatern.UpdateAttack();
                    if (!attackPatern.isTailAttack)
                    {
                        StartCoroutine(nameof(FireBallAttack));
                        break;
                    }
                    count = 0;
                }
            }
        }
        IEnumerator FireBallAttack()
        {
            int count = 0;
            state = State.FireballAttack;
            timeElapsed = 0;
            ridleyTail.OnAttack(false);
            while (health.MyHealth > 0 && !attackPatern.isTailAttack)
            {
                Instantiate(fireBall, firePoint.transform.position, Quaternion.identity, null);
                yield return new WaitForSeconds(attackPatern.fireBallAttackRate);
                count++;
                if (count >= attackPatern.fireBallsAmount)
                {
                    count = 0;
                    yield return new WaitForSeconds(idleTime);
                    attackPatern.UpdateAttack();
                }
                if (attackPatern.isTailAttack)
                {
                    StartCoroutine(nameof(TailAttack));
                    break;
                }
            }
        }
        private enum State
        {
            Upwards, TailAttack, FireballAttack, None
        }
        private struct AttackPatern
        {
            public bool agressive;
            public bool isTailAttack;
            public readonly int tailAttackAmount, fireBallsAmount;
            public readonly float fireBallAttackRate;
            public readonly bool[] tailAttacks;
            private int currentAttackIndex;
            public AttackPatern(bool agressive)
            {
                this.agressive = agressive;
                if (agressive)
                {
                    fireBallAttackRate = .45f;
                    fireBallsAmount = 11;
                    tailAttackAmount = 3;
                }
                else
                {
                    fireBallAttackRate = .65f;
                    fireBallsAmount = 7;
                    tailAttackAmount = 2;
                }
                tailAttacks = new bool[8];
                for (int i = 0; i < tailAttacks.Length; i++)
                {
                    int n = Random.Range(0, 2);
                    tailAttacks[i] = n == 0;
                }
                currentAttackIndex = 0;
                isTailAttack = tailAttacks[currentAttackIndex];
            }
            public void UpdateAttack()
            {
                currentAttackIndex++;
                if (currentAttackIndex > tailAttacks.Length - 1)
                    currentAttackIndex = 0;
                isTailAttack = tailAttacks[currentAttackIndex];
            }
        }
    }

}
