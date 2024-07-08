using System.Collections;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class FuneAI : EnemyBase, IBurnable
    {
        [SerializeField] float checkDistance = .08f;
        [SerializeField] float idleCooldown = 2;
        [SerializeField] BurnEffect burnEffect;
        [SerializeField] Transform body;
        [SerializeField] SkirtTail[] tail;
        private bool isTargetReached, isGoingBackwards, playerCatched, isMoving;
        Vector3 initialPosition, direction, detectedPlayerPosition;
        Coroutine burnCoroutine;
        private new void Awake()
        {
            base.Awake();
            Init();
            InitTail();
        }
        private new void OnEnable()
        {
            pDetect.OnDetection += StartMovingToPlayer;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= StartMovingToPlayer;
        }
        private void Update()
        {
            if (isMoving)
                MoveTowardsTarget();
        }
        private void FixedUpdate()
        {
            if (isGoingBackwards)
                base.SetVelocity(Vector2.zero);
            else
                base.SetVelocity(direction * CurrentSpeed);
        }
        void MoveTowardsTarget()
        {
            if (isGoingBackwards)
            {
                isTargetReached = IsTargetReached(initialPosition);

                if (!isTargetReached)
                    UpdateTailPositionBackwards();
                else
                {
                    SetInitialPosition();
                    return;
                }
            }
            else
            {
                CheckForPlayer();
                isTargetReached = IsTargetReached(detectedPlayerPosition);

                if (!isTargetReached)
                    UpdateTailPosition();
                else
                {
                    Vector2 newDirection = UpdateDirection(initialPosition);
                    StartCoroutine(SmoothDirectionUpdate(newDirection));
                    isGoingBackwards = true;
                }
            }
        }
        void CheckForPlayer()
        {
            bool playerInside = IsPlayerInsideCatchRadious();
            if (playerInside)
                CatchPlayer();
        }
        void UpdateTailPosition()
        {
            float step = CurrentSpeed * Time.deltaTime;
            tail[0].transform.position = Vector2.MoveTowards(tail[0].transform.position, transform.position, step);
            for (int i = 0; i < tail.Length - 1; i++)
            {
                SkirtTail nextTail = tail[i + 1];
                SkirtTail currentTail = tail[i];

                if (Vector2.Distance(nextTail.Position, currentTail.Position) >= .13f)
                {
                    nextTail.transform.position =
                        Vector2.MoveTowards(nextTail.Position, currentTail.Position, step);
                }
            }
        }
        Vector3 UpdateDirection(Vector3 targetDirection)
        {
            return (targetDirection - transform.position).normalized;
        }
        void UpdateTailPositionBackwards()
        {
            float step = CurrentSpeed * Time.deltaTime;
            Vector2 lastTail = tail[^1].transform.position;
            transform.position = Vector2.MoveTowards(transform.position, lastTail, step);
            tail[^1].transform.position = Vector2.MoveTowards(lastTail, body.position, step);
            for (int i = tail.Length - 2; i >= 0; i--)
            {
                SkirtTail currentTail = tail[i];
                SkirtTail nextTail = tail[i + 1];

                if (Vector2.Distance(nextTail.Position, currentTail.Position) >= .01f)
                {
                    currentTail.transform.position =
                        Vector2.MoveTowards(currentTail.Position, nextTail.Position, step);
                }
            }
        }

        void SetInitialPosition()
        {
            CurrentSpeed = 0;
            direction = Vector2.zero;
            isMoving = isTargetReached = isGoingBackwards = false;
            transform.position = initialPosition;
            StartCooldownAfterReachInitialPosition();
            ResetTail();
        }
        void ResetTail()
        {
            for (int i = 0; i < tail.Length; i++)
                tail[i].transform.position = initialPosition;
        }
        void Init()
        {
            CurrentSpeed = 0;
            direction = transform.right;
            body.SetParent(null);
            pDetect.transform.SetParent(null);
            initialPosition = transform.position;
        }
        private void StartMovingToPlayer()
        {
            if (isMoving)
                return;

            if (isTargetReached)
                return;

            CurrentSpeed = speed;
            detectedPlayerPosition = pDetect.GetPlayerTransformCenter();
            Vector2 playerDirection = pDetect.PlayerDirection(transform.position);
            StartCoroutine(SmoothDirectionUpdate(playerDirection));
            isMoving = true;
            pDetect.Pause = true;
        }
        IEnumerator SmoothDirectionUpdate(Vector2 directionTarget)
        {
            float timeElapsed = 0;
            while (timeElapsed < 1)
            {
                timeElapsed += Time.deltaTime;
                direction = Vector2.Lerp(direction, directionTarget, timeElapsed / 1);
                yield return null;
            }
        }
        private void InitTail()
        {
            for (int i = 0; i < tail.Length; i++)
                tail[i].transform.SetParent(null);
        }
        private void LateUpdate()
        {
            Anim.SetBool("Attack", isMoving);
        }
        private void CatchPlayer()
        {
            if (playerCatched)
                return;
            direction = Vector2.zero;
            pDetect.Controller.CatchByEnemy(true);
            StartCoroutine(HurtPlayer());
            CurrentSpeed = 0;
            playerCatched = true;
        }
        bool IsPlayerInsideCatchRadious()
        {
            Collider2D hit = Physics2D.OverlapCircle(transform.position, checkDistance, LayerMask.GetMask(Utilities.playerTag));
            return hit != null;
        }

        bool IsTargetReached(Vector2 target)
        {
            return Vector2.Distance(transform.position, target) <= .05f;
        }
        private void DropPlayer()
        {
            CurrentSpeed = speed;
            Vector2 newDirection = UpdateDirection(initialPosition);
            StartCoroutine(SmoothDirectionUpdate(newDirection));
            pDetect.Controller.CatchByEnemy(false);
            playerCatched = isTargetReached = false;
            isGoingBackwards = true;
        }
        IEnumerator HurtPlayer()
        {
            float time = 3;
            ApplyBurnEffect(burnEffect, pDetect.Health);
            yield return new WaitForSeconds(time);
            DropPlayer();
        }
        void StartCooldownAfterReachInitialPosition()
        {
            Invoke(nameof(StartCheckingAgain), idleCooldown);
        }
        void StartCheckingAgain()
        {
            pDetect.Pause = false;
        }
        private void OnDestroy()
        {
            for (int i = 0; i < tail.Length; i++)
                Destroy(tail[i].gameObject);
            Destroy(body.gameObject);
        }

        public void ApplyBurnEffect(BurnEffect burnEffect, PlayerHealth playerHealth)
        {
            bool isEffectApplied = playerHealth.TryApplyBurnEffect(burnEffect.type);
            if (isEffectApplied)
                burnCoroutine = StartCoroutine(BurnPlayer(burnEffect, playerHealth));
        }

        public void RemoveBurnEffect(BurnEffect burnEffect)
        {
        }

        public IEnumerator BurnPlayer(BurnEffect burnEffect, PlayerHealth playerHealth)
        {
            float elapsed = 0;
            while (elapsed < burnEffect.duration)
            {
                playerHealth.Burn(burnEffect.damagePerTick);
                yield return new WaitForSeconds(burnEffect.damageRate);
                elapsed += burnEffect.damageRate;
            }
        }
    }
}
