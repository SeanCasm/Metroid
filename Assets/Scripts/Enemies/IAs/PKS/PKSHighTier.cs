using System;
using MetroidDX.Data;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class PKSHighTier : Boss
    {
        [SerializeField] AttackState currentAttack = AttackState.Factory;
        [SerializeField] AnimationCurve animationCurve;
        [SerializeField] PKSFactory unitsFactory;
        [SerializeField] Transform roomMidPoint;
        [SerializeField] Transform[] teleportPoints;
        [SerializeField] Pool bulletsPool;
        float elapsedTime;
        int patternIndex = 0, attackCount = 0;
        bool isTargetReached, isInitialized, isAbleToAttack, isCooldown;
        Vector2 targetPosition, startPosition;
        Animator animator;
        Tuple<AttackState, int>[] attackPattern = new Tuple<AttackState, int>[5];
        private new void Start()
        {
            base.Start();
            if (!RuntimeData.instance.HasElementDestroyed(id))
            {
                animator = GetComponent<Animator>();
                attackPattern = InitPatternArray();
                startPosition = transform.position;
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

        }
        void OnFactoryAttack()
        {
            IncreaseElapsedTime();
            if (!isTargetReached)
            {
                var position = Vector2.Lerp(startPosition, targetPosition, animationCurve.Evaluate(elapsedTime / .5f));
                transform.position = position;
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
            transform.position = teleportPoints[UnityEngine.Random.Range(0, teleportPoints.Length)].position;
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
                    targetPosition = teleportPoints[0].position;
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
            this.attackCount = 3;

            attackArray[0] = Tuple.Create(AttackState.Factory, 3);
            attackArray[1] = Tuple.Create(AttackState.Hide, UnityEngine.Random.Range(3, 5));

            AttackState attack = (AttackState)Enum.GetValues(typeof(AttackState)).GetValue(UnityEngine.Random.Range(0, 2));
            attackArray[2] = Tuple.Create(attack, UnityEngine.Random.Range(3, 5));

            attackArray[3] = Tuple.Create(AttackState.Factory, 3);
            attackArray[4] = Tuple.Create(AttackState.Hide, UnityEngine.Random.Range(3, 5));

            return attackArray;
        }
        void IncreaseElapsedTime()
        {
            elapsedTime += Time.deltaTime;
        }
        void ResetElapsedTime()
        {
            elapsedTime = 0;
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
            int currentAngle = 0;
            for (int i = 0; i < 6; i++)
            {
                Vector2 direction = Quaternion.Euler(0, 0, currentAngle) * transform.right;
                bulletsPool.EnableNextPoolObject(direction);
                currentAngle += 60;
            }
        }
        public override void OnDeath()
        {
            animator.enabled = false;
            base.OnDeath();
        }
        private enum AttackState
        {
            Hide, Factory
        }
    }
}