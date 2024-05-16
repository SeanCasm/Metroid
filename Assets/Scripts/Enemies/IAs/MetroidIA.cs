using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class MetroidIA : EnemyBase
    {
        [Header("Configuration")]
        [SerializeField] float damageRate;
        [SerializeField] float catchRadius;
        [SerializeField] int drainAmount = 1;
        [SerializeField] Transform catchPlayer;
        [SerializeField] LayerMask playerLayer;
        private bool onPlayer, followPlayer, draining;
        private bool canCheck;
        private IBurnable pHealth;
        private new void Awake()
        {
            base.Awake();
            pHealth = FindObjectOfType<PlayerHealth>();
            Anim.speed = 0;
        }
        private new void OnEnable()
        {
            base.OnEnable();
            pDetect.OnDetection += EnableComp;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= EnableComp;
            StopBurn();
        }
        private void Update()
        {
            if (canCheck && Time.timeScale > 0)
            {
                var hit = Physics2D.OverlapCircle(catchPlayer.position, catchRadius, playerLayer);
                onPlayer = hit != null;
                if (onPlayer && !draining)
                {
                    Damage();
                    Anim.SetFloat("Anim speed", 2f);
                }
                else if (!onPlayer)
                {
                    if (draining)
                        StopBurn();
                    draining = false;
                    CancelInvoke(nameof(Damage));
                    Anim.SetFloat("Anim speed", 1f);
                }
                Vector3 position = pDetect.GetPlayerTransformCenter();

                if ((pDetect.IsDetected || followPlayer) && !onPlayer)
                {
                    followPlayer = true;
                    transform.position = Vector2.MoveTowards(transform.position, position, CurrentSpeed * Time.deltaTime);
                }
                else if (onPlayer)
                {
                    transform.position = position;
                }
            }
        }
        private void EnableComp()
        {
            Anim.speed = 1;
        }
        private void Attack()
        {
            canCheck = true;
        }
        public void OnFreeze(bool freezed)
        {
            canCheck = !freezed;
            onPlayer = false;
        }
        public void Knockout(int time)
        {
            onPlayer = canCheck = false;
            Anim.SetFloat("Anim speed", 1);
            Anim.SetBool("Knockout", true);
            CurrentSpeed = 0;
            StopBurn();
            Anim.speed = 1;
            Invoke(nameof(StopKnockout), time);
        }
        void StopKnockout()
        {
            Anim.SetBool("Knockout", false);
        }
        void Animation_RestartCheck()
        {
            canCheck = true;
            CurrentSpeed = speed;
        }
        void StopBurn()
        {
            pHealth.StopBurn(gameObject.GetInstanceID());
        }

        void Damage()
        {
            enemyHealth.Take(-drainAmount / 2);
            Burn burn = new(gameObject.GetInstanceID(), BurnType.Another);
            pHealth.TakeByBurn(drainAmount, damageRate, burn);
            draining = true;
        }
    }
}