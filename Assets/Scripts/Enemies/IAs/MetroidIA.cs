using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class MetroidIA : EnemyBase
    {
        [Header("Configuration")]
        [SerializeField] float slowAppliedToPlayer = .15f;
        [SerializeField] float damageRate;
        [SerializeField] float catchRadius;
        [SerializeField] int drainAmount = 1;
        [SerializeField] Transform catchPlayer;
        [SerializeField] LayerMask playerLayer;
        private bool onPlayer, draining;
        private bool canCheck, slowApplied;
        private Vector2 playerDirection = Vector2.zero;
        private IBurnable pHealth;
        ISlowable playerSlowable;
        SlowData slowData;
        private new void Awake()
        {
            base.Awake();
            slowData = new(SlowType.Enemy, slowAppliedToPlayer);
            pHealth = FindObjectOfType<PlayerHealth>();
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
            StopBurn();
        }
        private void Update()
        {
            if (canCheck && Time.timeScale > 0)
            {
                onPlayer = IsPlayerInsideCatchRadious();
                if (onPlayer && !draining)
                {
                    draining = true;
                    Damage();
                    Anim.SetFloat("animSpeed", 2f);
                }
                else if (!onPlayer)
                {
                    if (draining)
                        StopBurn();
                    draining = false;
                    CancelInvoke(nameof(Damage));
                    Anim.SetFloat("animSpeed", 1f);
                }
                Move();
            }
        }
        bool IsPlayerInsideCatchRadious()
        {
            Collider2D hit = Physics2D.OverlapCircle(catchPlayer.position, catchRadius, playerLayer);
            return hit != null && Vector2.Distance(catchPlayer.position, hit.bounds.center) < .04f;
        }
        void Move()
        {
            if (pDetect.IsDetected)
                playerDirection = pDetect.PlayerDirection(catchPlayer.position);
        }
        private void FixedUpdate()
        {
            if (pDetect.IsDetected && !onPlayer)
                base.SetVelocity(CurrentSpeed * playerDirection);
            else if (onPlayer)
                base.SetVelocity(pDetect.Controller.Rigid.velocity);
        }
        private void PlayerDetected()
        {
            Anim.SetFloat("animSpeed", 1f);
        }
        private void Attack()
        {
            canCheck = true;
            CurrentSpeed = speed;
        }
        public void OnFreeze(bool freezed)
        {
            canCheck = !freezed;
            if (draining)
                StopBurn();
            draining = onPlayer = false;
            Anim.SetFloat("animSpeed", 0);
        }
        public void Knockout(int time)
        {
            if (draining)
                StopBurn();
            draining = onPlayer = canCheck = false;
            Anim.SetFloat("animSpeed", 1);
            Anim.SetBool("Knockout", true);
            CurrentSpeed = 0;
            Anim.speed = 1;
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
        void StopBurn()
        {
            pHealth.StopBurn(gameObject.GetInstanceID());
            if (slowApplied)
            {
                slowApplied = false;
                playerSlowable?.RevokeSlow(slowData);
            }
        }

        void Damage()
        {
            enemyHealth.Take(-drainAmount / 2);
            playerSlowable ??= pDetect.Player.GetComponent<ISlowable>();
            playerSlowable.ApplySlow(slowData);
            slowApplied = true;
            Burn burn = new(gameObject.GetInstanceID(), BurnType.Another);
            pHealth.TakeByBurn(drainAmount, damageRate, burn);
        }
    }
}