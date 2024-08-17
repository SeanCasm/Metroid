using System;
using MetroidDX.Data;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class PKSHighTier : Boss
    {
        [SerializeField] float speed = 1;
        [SerializeField] AttackState currentAttack = AttackState.Factory;
        [SerializeField] AnimationCurve animationCurve;
        [SerializeField] PKSFactory unitsFactory;
        [SerializeField] Transform roomMidPoint;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] GameObject ghostPrefab;
        [SerializeField] Pool bulletsPool;
        float elapsedTime;
        int patternIndex = 0, attackCount = 0;
        bool isTargetReached, isInitialized, isAbleToAttack, isCooldown;
        Vector2 targetPosition, startPosition;
        Animator animator;
        PlayerController player;
        Ghost ghost;
        Tuple<AttackState, int>[] attackPattern = new Tuple<AttackState, int>[6];
        private new void Start()
        {
            base.Start();
            if (!RuntimeData.instance.HasElementDestroyed(id))
            {
                animator = GetComponent<Animator>();
                attackPattern = InitPatternArray();
                ShufflePatternArray(attackPattern);
                startPosition = transform.position;
                player = FindObjectOfType<PlayerController>();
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
                case AttackState.Hide:
                    OnHideAttack();
                    break;
                case AttackState.Factory:
                    OnFactoryAttack();
                    break;
            }
        }
        private void LateUpdate()
        {
            bool isFiring = currentAttack == AttackState.Hide && isAbleToAttack;
            bool isUsingFactory = currentAttack == AttackState.Factory && isTargetReached;

            animator.SetBool("Fire", isFiring && !isCooldown);
            animator.SetBool("Factory", isUsingFactory && !isCooldown);

            UpdateGhost();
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

        void OnHideAttack()
        {
            if (isAbleToAttack)
            {

            }
            else
            {
                IncreaseElapsedTime();
                if (elapsedTime >= 1)
                {
                    isAbleToAttack = true;
                }
            }
        }
        void Animation_StartTeleport()
        {
            if (attackCount <= 0)
            {
                ChangePattern();
                return;
            }
            attackCount--;
            transform.position = player.TransformCenter;
            isTargetReached = true;
        }
        void ChangePattern()
        {
            patternIndex++;
            if (patternIndex == attackPattern.Length)
                patternIndex = 0;
            isTargetReached = isAbleToAttack = false;
            currentAttack = attackPattern[patternIndex].Item1;
            attackCount = attackPattern[patternIndex].Item2;
            startPosition = transform.position;
            ResetElapsedTime();
            switch (currentAttack)
            {
                case AttackState.Hide:
                    targetPosition = player.TransformCenter;
                    break;
                case AttackState.Factory:
                    targetPosition = roomMidPoint.position;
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
                    case AttackState.Hide:
                        attackCount = UnityEngine.Random.Range(3, 5);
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
        void Animation_StopCooldown()
        {
            isCooldown = false;
            ChangePattern();
        }
        void Animation_InitFactory()
        {
            targetPosition = roomMidPoint.position;
            isTargetReached = isInitialized = true;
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
        void Animation_StartAttack()
        {
            for (int i = 0; i < 3; i++)
            {
                var directionRandom = UnityEngine.Random.insideUnitCircle.normalized;
                bulletsPool.EnableNextPoolObject(directionRandom);
            }
            var direction = (player.TransformCenter - transform.position).normalized;
            bulletsPool.EnableNextPoolObject(direction);
        }
        public override void OnDeath()
        {
            animator.enabled = false;
            Destroy(ghost.gameObject);
            base.OnDeath();
        }
        private enum AttackState
        {
            Hide, Factory
        }
    }
}