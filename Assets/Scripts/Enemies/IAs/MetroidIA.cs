using System.Collections;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class MetroidIA : EnemyBase<PlayerDetector>, IBurner
    {
        [Header("Configuration")]
        [SerializeField] float catchRadius;
        [SerializeField] BurnEffect burnEffect;
        [SerializeField] SlowData slowData;
        [SerializeField] Transform catchPlayer;
        [SerializeField] LayerMask playerLayer;
        [SerializeField] AudioClip knockoutClip;
        private bool isPlayerInside, isDraining;
        private bool canCheck, slowApplied;
        float movementRate;
        private Vector2 playerDirection = Vector2.zero;
        Coroutine burnCoroutine;
        ISlowable[] playerSlowable;
        private new void Awake()
        {
            base.Awake();
            Anim.speed = 0;
            CurrentSpeed = 0;
        }
        private new void OnEnable()
        {
            base.OnEnable();
            pDetect.OnDetection += PlayerDetected;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= PlayerDetected;
            RemoveBurnEffect(burnEffect);
            RemoveSlow();
        }
        private void Update()
        {
            if (canCheck && Time.timeScale > 0)
            {
                isPlayerInside = IsPlayerInsideCatchRadious();
                if (isPlayerInside && !isDraining)
                {
                    transform.position = pDetect.GetPlayerTransformCenter();
                    isDraining = true;
                    ApplyBurnEffect(burnEffect, pDetect.Health);
                    Anim.SetFloat("animSpeed", 2f);
                }
                else if (!isPlayerInside)
                {
                    if (isDraining)
                    {
                        RemoveBurnEffect(burnEffect);
                        RemoveSlow();
                    }
                    isDraining = false;
                    Anim.SetFloat("animSpeed", 1f);
                    Move();
                }
            }
        }
        bool IsPlayerInsideCatchRadious()
        {
            Collider2D hit = Physics2D.OverlapCircle(catchPlayer.position, catchRadius, playerLayer);
            return hit != null;
        }
        void Move()
        {
            movementRate += Time.deltaTime;
            if (pDetect.IsDetected && movementRate >= .1f)
            {
                playerDirection = pDetect.PlayerDirection(catchPlayer.position);
                movementRate = 0;
            }
        }
        private void FixedUpdate()
        {
            if (canCheck)
            {
                if (pDetect.IsDetected && !isPlayerInside)
                    base.SetVelocity(CurrentSpeed * playerDirection);
                else if (isPlayerInside)
                    base.SetVelocity(pDetect.Controller.Rigid.velocity);
            }
            else
                base.SetVelocity(Vector2.zero);
        }
        private void PlayerDetected()
        {
            Anim.SetFloat("animSpeed", 1f);
        }
        private void Attack()
        {
            base.PlayAttackClip();
            canCheck = true;
            CurrentSpeed = speed;
        }
        public void OnFreeze(bool freezed)
        {
            canCheck = !freezed;
            if (isDraining)
                RemoveBurnEffect(burnEffect);
            RemoveSlow();
            isDraining = isPlayerInside = false;
            playerDirection = Vector2.zero;
            Anim.SetFloat("animSpeed", 0);
        }
        public void Knockout(int time)
        {
            if (isDraining)
                RemoveBurnEffect(burnEffect);
            RemoveSlow();
            isDraining = isPlayerInside = canCheck = false;
            Anim.SetFloat("animSpeed", 1);
            playerDirection = Vector2.zero;
            Anim.SetBool("Knockout", true);
            CurrentSpeed = 0;
            Anim.speed = 1;
            audioSource.clip = knockoutClip;
            audioSource.Play();
            Invoke(nameof(StopKnockout), time);
        }
        void StopKnockout()
        {
            Anim.SetBool("Knockout", false);
            Anim.SetFloat("animSpeed", 1);
        }
        void Animation_RestartCheck()
        {
            canCheck = true;
            CurrentSpeed = speed;
        }
        void RemoveSlow()
        {
            if (slowApplied)
            {
                slowApplied = false;
                slowData.RevokeSlow(playerSlowable);
            }
        }
        public void ApplyBurnEffect(BurnEffect burnEffect, PlayerHealth playerHealth)
        {
            bool isEffectApplied = playerHealth.TryApplyBurnEffect(burnEffect.type);
            if (isEffectApplied)
            {
                playerSlowable ??= pDetect.Player.GetComponents<ISlowable>();
                slowData.ApplySlow(playerSlowable);
                slowApplied = true;
                burnCoroutine = StartCoroutine(BurnPlayer(burnEffect, playerHealth));
            }
        }

        public void RemoveBurnEffect(BurnEffect burnEffect)
        {
            if (burnCoroutine != null)
                StopCoroutine(burnCoroutine);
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