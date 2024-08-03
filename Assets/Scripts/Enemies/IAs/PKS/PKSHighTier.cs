using System;
using MetroidDX.Data;
using MetroidDX.Player;
using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Enemies.AI
{
    public class PKSHighTier : Boss
    {
        [SerializeField] float speed = 1;
        [SerializeField] AttackState currentAttack = AttackState.Factory;
        [SerializeField] AnimationCurve animationCurve;
        [SerializeField] PKSFactory unitsFactory;
        [SerializeField] Transform roomMidPoint, shield2;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] GameObject ghostPrefab;
        [SerializeField] UnityEvent<bool> onLaserAttackStart;
        float currentSpeed, elapsedTime, targetSpeed;
        int patternIndex = 0, attackCount = 0, direction = 0;
        bool isTargetReached, isInitialized, isAbleToAttack, isPreparingLaserAttack, isCooldown;
        Vector2 targetPosition, startPosition;
        Animator animator;
        Transform player;
        Ghost ghost;
        Tuple<AttackState, int>[] attackPattern = new Tuple<AttackState, int>[6];
        private new void Start()
        {
            base.Start();
            if (!RuntimeData.instance.HasBoss(id))
            {
                animator = GetComponent<Animator>();
                currentSpeed = speed;
                targetSpeed = speed * 1.5f;
                attackPattern = InitPatternArray();
                ShufflePatternArray(attackPattern);
                startPosition = transform.position;
                player = FindObjectOfType<PlayerController>().transform;
                InitGhost();
            }
        }
        private void Update()
        {
            if (!isInitialized || isCooldown)
                return;
            isCooldown = attackCount == 0;
            switch (currentAttack)
            {
                case AttackState.Laser:
                    OnLaserAttack();
                    RotateShield(1);
                    break;
                case AttackState.SlowLaser:
                    OnSlowLaserAttack();
                    RotateShield(15);
                    break;
                case AttackState.Factory:
                    OnFactoryAttack();
                    RotateShield(1);
                    break;
            }
        }
        private void LateUpdate()
        {
            bool isFiring = currentAttack == AttackState.Laser && isTargetReached;
            bool isSlowLaserAttack = currentAttack == AttackState.SlowLaser && isAbleToAttack;
            bool isUsingFactory = currentAttack == AttackState.Factory && isTargetReached;

            animator.SetBool("Laser", isFiring && !isCooldown);
            animator.SetBool("SlowLaser", isSlowLaserAttack && !isCooldown);
            animator.SetBool("Factory", isUsingFactory && !isCooldown);

            UpdateGhost();
        }
        void RotateShield(float anglesPerFrame)
        {
            if (Time.timeScale > 0)
                shield2.Rotate(new(0, 0, anglesPerFrame));
        }
        void UpdateGhost()
        {
            if (Time.frameCount % 5 == 0)
                ghost.UpdatePosition(spriteRenderer.sprite, false, transform);
        }
        void OnFactoryAttack()
        {
            IncreaseElapsedTime();
            if (!isTargetReached)
            {
                float xPosition = Mathf.Lerp(startPosition.x, targetPosition.x, animationCurve.Evaluate(elapsedTime / .5f));
                transform.position = Vector2.right * xPosition + Vector2.up * transform.position.y;
            }

            if (Vector2.Distance(transform.position, targetPosition) < .01f)
            {
                isAbleToAttack = isTargetReached = true;
            }
        }
        void OnSlowLaserAttack()
        {
            if (isAbleToAttack)
            {
                IncreaseElapsedTime();
                var hit = Physics2D.Raycast(transform.position, transform.right * direction, .2f, LayerMask.GetMask("Ground"));
                if (elapsedTime < 1)
                    currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, animationCurve.Evaluate(elapsedTime / 1));

                transform.position = transform.position + (currentSpeed * direction * Time.deltaTime * Vector3.right);
                if (hit.collider != null)
                {
                    direction *= -1;
                    attackCount--;
                }
            }
            else
            {
                if (!isTargetReached)
                    transform.position = Vector3.MoveTowards(transform.position, targetPosition, currentSpeed * Time.deltaTime);

                if (Vector2.Distance(transform.position, targetPosition) < .01f)
                {
                    isAbleToAttack = isTargetReached = true;
                }
            }
        }
        void OnLaserAttack()
        {
            if (isAbleToAttack)
            {
                IncreaseElapsedTime();
                if (!isPreparingLaserAttack)
                {
                    isPreparingLaserAttack = true;
                }
                if (elapsedTime >= .75f)
                {
                    attackCount--;
                    isTargetReached = isPreparingLaserAttack = isAbleToAttack = false;
                    ResetElapsedTime();
                    startPosition = transform.position;
                    targetPosition = GetLaserAttackPosition();
                }
            }
            else
            {
                if (!isTargetReached)
                {
                    IncreaseElapsedTime();
                    float xPosition = Mathf.Lerp(startPosition.x, targetPosition.x, animationCurve.Evaluate(elapsedTime / .5f));
                    transform.position = Vector2.right * xPosition + Vector2.up * transform.position.y;
                }

                if (Vector2.Distance(transform.position, targetPosition) < .01f)
                {
                    isTargetReached = isPreparingLaserAttack = true;
                }

                if (isPreparingLaserAttack)
                {
                    onLaserAttackStart?.Invoke(true);
                    isPreparingLaserAttack = false;
                    ResetElapsedTime();
                    Invoke(nameof(StartLaserAttack), .25f);
                }
            }
        }
        void ChangePattern()
        {
            patternIndex++;
            currentSpeed = speed;
            if (patternIndex == attackPattern.Length)
                patternIndex = 0;
            isTargetReached = isAbleToAttack = false;
            currentAttack = attackPattern[patternIndex].Item1;
            attackCount = attackPattern[patternIndex].Item2;
            startPosition = transform.position;
            ResetElapsedTime();
            switch (currentAttack)
            {
                case AttackState.Laser:
                    targetPosition = GetLaserAttackPosition();
                    break;
                case AttackState.Factory:
                    targetPosition = roomMidPoint.position;
                    break;
                case AttackState.SlowLaser:
                    targetPosition = GetLaserAttackPosition();
                    direction = player.position.x >= transform.position.x ? 1 : -1;
                    break;
            }
        }
        Tuple<AttackState, int>[] InitPatternArray()
        {
            int arrayLength = this.attackPattern.Length;
            Tuple<AttackState, int>[] attackArray = new Tuple<AttackState, int>[arrayLength];
            int countFire = UnityEngine.Random.Range(2, 4);
            this.attackCount = countFire;
            attackArray[0] = Tuple.Create(AttackState.Factory, countFire);

            Array states = Enum.GetValues(typeof(AttackState));
            int stateIndex = 0;

            for (int i = 1; i < arrayLength; i++)
            {
                int attackCount = 0;
                AttackState attack = (AttackState)states.GetValue(stateIndex);
                switch (attack)
                {
                    case AttackState.Laser:
                        attackCount = UnityEngine.Random.Range(3, 6);
                        break;
                    case AttackState.SlowLaser:
                        attackCount = 3;
                        break;
                    case AttackState.Factory:
                        attackCount = UnityEngine.Random.Range(2, 4);
                        break;
                }

                attackArray[i] = Tuple.Create(attack, attackCount);
                stateIndex++;
                if (stateIndex >= states.Length)
                    stateIndex = 0;
            }


            return attackArray;
        }
        Vector3 GetLaserAttackPosition()
        {
            return new(player.position.x, transform.position.y);
        }
        void InitGhost()
        {
            ghost = Instantiate(ghostPrefab, transform.position, Quaternion.identity, null).GetComponent<Ghost>();
            ghost.Init(5, true);
        }
        void IncreaseElapsedTime()
        {
            elapsedTime += Time.deltaTime;
        }
        void ResetElapsedTime()
        {
            elapsedTime = 0;
        }
        void ShufflePatternArray(Tuple<AttackState, int>[] pattern)
        {
            int arrayLength = this.attackPattern.Length;
            for (int i = 1; i < arrayLength; i++)
            {
                int randomIndex = UnityEngine.Random.Range(1, arrayLength);
                (pattern[randomIndex], pattern[i]) = (pattern[i], pattern[randomIndex]);
            }
        }
        void Animation_DecreaseSpeed()
        {
            targetSpeed = speed / 2;
            currentSpeed = speed;
            ResetElapsedTime();
        }
        void Animation_IncreaseSpeed()
        {
            targetSpeed = speed * 1.5f;
            currentSpeed = 0;
            ResetElapsedTime();
        }
        void Animation_StopCooldown()
        {
            isCooldown = false;
            ChangePattern();
        }
        void Animation_InitFactory()
        {
            targetPosition = roomMidPoint.position;
            isTargetReached = isInitialized = true;
            onLaserAttackStart?.Invoke(false);
        }
        void Animation_CreateUnit()
        {
            if (attackCount <= 0)
            {
                ChangePattern();
                return;
            }
            unitsFactory.Create(3);
            attackCount--;
        }
        void StartLaserAttack()
        {
            elapsedTime = 0;
            isAbleToAttack = true;
            onLaserAttackStart?.Invoke(false);
        }
        public override void OnDeath()
        {
            animator.enabled = false;
            currentSpeed = 0;
            base.OnDeath();
        }
        private void OnDestroy()
        {
            Destroy(ghost.gameObject);
        }
        private enum AttackState
        {
            Laser, SlowLaser, Factory
        }
    }
}