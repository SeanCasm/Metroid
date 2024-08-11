using UnityEngine;
using MetroidDX.Data;
using System;
using UnityEngine.Events;
using MetroidDX.Player;

namespace MetroidDX.Enemies.AI
{
    public class RidleyIA : Boss
    {
        [SerializeField] float speed = 1, fireRate = .3f;
        [SerializeField] Pool pool;
        [SerializeField] Transform rightSideFireAttackSpot, leftSideFireAttackSpot;
        [SerializeField] Animator animHead, animNeck, animTail, animBody, animRoot;
        [SerializeField] UnityEvent<bool> onGroundHit;
        [SerializeField] AudioSource attackAudioSource;
        Transform player;
        AttackState currentAttack = AttackState.Fire;
        int patternIndex = 0, attackCount = 0;
        float currentSpeed, elapsedTime = 0;
        string currentFireballDirection = "Mid";
        bool isTargetReached, isInitialized, isAbleToAttack, isPreparingGroundhit, isGroundReached;
        Vector2 targetPosition;
        Tuple<AttackState, int>[] attackPattern = new Tuple<AttackState, int>[6];
        new void Start()
        {
            base.Start();
            if (!RuntimeData.instance.HasElementDestroyed(id))
            {
                currentSpeed = speed;
                player = FindObjectOfType<PlayerController>().transform;
                attackPattern = InitPattern();
            }
        }

        void Update()
        {
            Actions();
        }
        private void LateUpdate()
        {
            bool isFiring = currentAttack == AttackState.Fire && isTargetReached;
            bool isGroundAttack = currentAttack == AttackState.GroundHit && isPreparingGroundhit;

            animRoot.SetBool("Fire", isFiring);
            animRoot.SetBool("Ground", isGroundAttack);
            animTail.SetBool("Attack", isGroundAttack);

            bool isAttacking = isFiring || isGroundAttack;
            animHead.SetBool("Attack", isAttacking);
            animNeck.SetBool("Attack", isAttacking);
        }
        void Actions()
        {
            if (!isInitialized)
                return;
            switch (currentAttack)
            {
                case AttackState.Fire:
                    if (!isTargetReached)
                        transform.position = Vector2.MoveTowards(transform.position, targetPosition, currentSpeed * Time.deltaTime);
                    if (Vector2.Distance(transform.position, targetPosition) < .001f)
                        isTargetReached = true;
                    if (isTargetReached && isAbleToAttack)
                    {
                        elapsedTime += Time.deltaTime;
                        if (elapsedTime >= fireRate && attackCount > 0)
                        {
                            Vector2 direction = GetWeaponTarget().normalized;
                            pool.EnableNextPoolObject(direction);
                            if (!attackAudioSource.isPlaying)
                                attackAudioSource.Play();
                            attackCount--;
                            elapsedTime = 0;
                        }

                        if (attackCount == 0)
                            ChangePattern();
                    }
                    break;
                case AttackState.GroundHit:
                    if (!isAbleToAttack)
                    {
                        if (!isTargetReached)
                            transform.position = Vector2.MoveTowards(transform.position, targetPosition, currentSpeed * Time.deltaTime);

                        if (Vector2.Distance(transform.position, targetPosition) < .01f)
                        {
                            isTargetReached = true;
                            isPreparingGroundhit = true;
                        }
                    }
                    else
                    {
                        if (!isTargetReached)
                            transform.position = Vector2.MoveTowards(transform.position, targetPosition, currentSpeed * 3 * Time.deltaTime);
                        else
                        {
                            onGroundHit?.Invoke(true);
                            isGroundReached = true;
                        }
                        if (elapsedTime >= .1f && isGroundReached)
                        {
                            onGroundHit?.Invoke(false);
                            isGroundReached = false;
                        }

                        if (Vector2.Distance(transform.position, targetPosition) < .01f)
                        {
                            isTargetReached = true;
                            elapsedTime += Time.deltaTime;
                            if (elapsedTime >= 1)
                            {
                                elapsedTime = 0;
                                animRoot.enabled = true;
                                isPreparingGroundhit = isTargetReached = isAbleToAttack = false;
                                attackCount--;
                                targetPosition = new(player.position.x, rightSideFireAttackSpot.position.y);
                            }
                        }

                        if (attackCount == 0)
                            ChangePattern();
                    }
                    break;
            }
        }
        void Animation_UpdateGroundAttack()
        {
            attackCount--;
        }
        void Animation_InitFireAttack()
        {
            isAbleToAttack = true;
        }
        void Animation_GroundHit()
        {
            isAbleToAttack = true;
            isTargetReached = false;
            targetPosition = new(transform.position.x, 7.4f);
            animRoot.enabled = false;
        }
        void ChangePattern()
        {
            elapsedTime = 0;
            patternIndex++;
            if (patternIndex == attackPattern.Length)
                patternIndex = 0;
            isTargetReached = isAbleToAttack = false;
            currentAttack = attackPattern[patternIndex].Item1;
            attackCount = attackPattern[patternIndex].Item2;
            if (currentAttack == AttackState.GroundHit)
            {
                targetPosition = new(player.position.x, rightSideFireAttackSpot.position.y);
            }
            else
            {
                bool leftSide = UnityEngine.Random.Range(0, 2) == 0;
                targetPosition = leftSide ? leftSideFireAttackSpot.position : rightSideFireAttackSpot.position;
                animRoot.SetBool("Left", leftSide);
            }
        }
        Vector2 GetWeaponTarget()
        {
            switch (currentFireballDirection)
            {
                case "Top":
                    currentFireballDirection = "Bottom";
                    return player.position + Vector3.up * 1f - transform.position;
                case "Mid":
                    currentFireballDirection = "Top";
                    return player.position + Vector3.up * .16f - transform.position;
                case "Bottom":
                    currentFireballDirection = "Mid";
                    return player.position - Vector3.up * .6f - transform.position;
                default:
                    return player.position + Vector3.up * .16f - transform.position;
            }
        }
        Tuple<AttackState, int>[] InitPattern()
        {
            int arrayLength = this.attackPattern.Length;
            Tuple<AttackState, int>[] attackArray = new Tuple<AttackState, int>[arrayLength];
            int countFire = UnityEngine.Random.Range(12, 16);
            this.attackCount = countFire;
            attackArray[0] = Tuple.Create(AttackState.Fire, countFire);

            Array states = Enum.GetValues(typeof(AttackState));
            int stateIndex = 0;

            for (int i = 1; i < 6; i++)
            {
                AttackState attack = (AttackState)states.GetValue(stateIndex);
                int attackCount = 0;

                switch (attack)
                {
                    case AttackState.Fire:
                        attackCount = UnityEngine.Random.Range(12, 17);
                        break;
                    case AttackState.GroundHit:
                        attackCount = UnityEngine.Random.Range(3, 4);
                        break;
                }
                attackArray[i] = Tuple.Create(attack, attackCount);
                stateIndex++;
                if (stateIndex >= states.Length)
                    stateIndex = 0;
            }
            return attackArray;
        }
        void Animation_InitFireRight()
        {
            targetPosition = rightSideFireAttackSpot.position;
            animRoot.SetBool("Left", false);
            isInitialized = true;
            currentAttack = AttackState.Fire;
        }
        void Animation_InitFly()
        {
            animBody.SetBool("Fly", true);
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

        private enum AttackState
        {
            Fire, GroundHit
        }
    }
}