using System.Collections;
using UnityEngine;
using MetroidDX.Player;

namespace MetroidDX.Enemies.IA
{
    public class RidleyIA : Boss
    {
        [SerializeField] Animator animHead, animNeck, animTail, animMain;
        [SerializeField] GameObject fireBall, firePoint, blackHole;
        [SerializeField] float speed, beginNeutralTime, movementRange = .08f;
        [SerializeField] int fireBallAmount;
        [SerializeField] AnimationCurve upwardsCurve;
        GameObject player;
        State state = State.Idle;
        float currentSpeed, timeElapsed;
        BossHealth health;
        bool IsAttacking => state == State.Attack;
        bool IsUpwards => state == State.Upwards;
        bool IsMoving => state == State.Move;
        bool movingDownwards = true;
        Vector2 upwardsStartPos, movingStartPos;
        AttackPatern attackPatern = new();

        new void Start()
        {
            base.Start();
            upwardsStartPos = transform.position;
            currentSpeed = speed;
            health = GetComponentInChildren<BossHealth>();
            player = FindObjectOfType<PlayerController>().gameObject;
            attackPatern = new(Random.Range(3, 5), Random.Range(0, 2) == 0, Random.Range(0, 2) == 0);
            StartCoroutine("Attack");
        }

        void Update()
        {

            if (IsUpwards)
            {
                timeElapsed += Time.deltaTime;
                float t = upwardsCurve.Evaluate(timeElapsed / 1);
                Vector2 targetPosition = upwardsStartPos + (Vector2.up * .16f * 6);
                Vector2 newPos = Vector2.Lerp(upwardsStartPos, targetPosition, t);
                transform.position = newPos;
                if (timeElapsed >= 1)
                {
                    state = State.Move;
                    movingStartPos = targetPosition;
                    timeElapsed = 0;
                    transform.position = targetPosition;
                }
            }
            else if (IsMoving)
            {
                timeElapsed += Time.deltaTime;
                float t = upwardsCurve.Evaluate(timeElapsed / 1);
                Vector2 direction = Vector2.up * movementRange;
                Vector2 targetPosition;
                targetPosition = movingDownwards ? movingStartPos - direction : movingStartPos + direction;
                Vector2 newPos = Vector2.Lerp(movingStartPos, targetPosition, t);
                transform.position = new(transform.position.x, newPos.y);
                if (timeElapsed >= 1)
                {
                    movingDownwards = !movingDownwards;
                    movingStartPos = transform.position;
                    timeElapsed = 0;
                }
            }

            if (attackPatern.isTailAttack)
            {
            }
            else
            {

            }

            if (player.transform.position.x > transform.position.x) transform.localScale = new Vector3(-1, 1);
            else transform.localScale = new Vector3(1, 1);
        }
        private void LateUpdate()
        {
            animHead.SetBool("Attack", IsAttacking);
            animNeck.SetBool("Attack", IsAttacking);
            animTail.SetBool("Attack", IsAttacking);
        }
        public void OnDamage()
        {
            if (health.MyHealth < health.maxHealth / 2)
            {

            }
        }
        IEnumerator Attack()
        {
            yield return new WaitForSeconds(beginNeutralTime);
            animMain.SetTrigger("Fly");
            yield return new WaitForSeconds(.35f);
            state = State.Upwards;
            int count = 0;
            while (health.MyHealth > 0 && IsAttacking)
            {
                Instantiate(fireBall, firePoint.transform.position, Quaternion.identity, null);
                yield return new WaitForSeconds(fireBallAmount / attackPatern.attackTime);
                count++;
                if (count >= fireBallAmount)
                {
                    count = 0;
                    yield return new WaitForSeconds(beginNeutralTime);
                }
            }
        }
        private enum State
        {
            Attack, Upwards, Move, Idle
        }
        private struct AttackPatern
        {
            public int attackTime;
            public bool isBlackHoleLast;
            public bool isTailAttack;
            public AttackPatern(int attackTime, bool isBlackHoleLast, bool isTailAttack)
            {
                this.attackTime = attackTime;
                this.isBlackHoleLast = isBlackHoleLast;
                this.isTailAttack = isTailAttack;
            }
        }
    }

}
