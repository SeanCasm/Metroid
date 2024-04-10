using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class MetroidIA : EnemyBase
    {
        [Header("Configuration")]
        [SerializeField] float damageRate;
        [SerializeField] float sideRotation, catchRadius;
        [SerializeField] int drainAmount = 1;
        [SerializeField] Transform catchPlayer;
        [SerializeField] LayerMask playerLayer;
        [SerializeField] Collider2D hurtbox;
        private bool onPlayer, followPlayer, draining;
        public bool canCheck { get; set; }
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
            pHealth.StopBurn();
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
                    hurtbox.isTrigger = true;
                    Anim.SetFloat("Anim speed", 2f);
                }
                else if (!onPlayer)
                {
                    if (draining)
                        pHealth.StopBurn();
                    draining = hurtbox.isTrigger = false;
                    CancelInvoke(nameof(Damage));
                    Anim.SetFloat("Anim speed", 1f);
                }

                if ((pDetect.IsDetected || followPlayer) && !onPlayer)
                {
                    followPlayer = true;
                    if (transform.position.x < pDetect.GetPlayerTransformCenter().x)
                        transform.rotation = Quaternion.Euler(0, 0, -sideRotation);
                    else
                        transform.rotation = Quaternion.Euler(0, 0, sideRotation);
                    transform.position = Vector2.MoveTowards(transform.position, pDetect.GetPlayerTransformCenter(), speed * Time.deltaTime);
                }
                else if (onPlayer)
                {
                    transform.SetPositionAndRotation(pDetect.GetPlayerTransformCenter(), Quaternion.Euler(0, 0, 0));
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
            hurtbox.enabled = true;
        }
        public void OnFreeze(bool freezed)
        {
            canCheck = !freezed;
            onPlayer = false;
        }

        void Damage()
        {
            enemyHealth.Take(-drainAmount / 2);
            pHealth.TakeByBurn(drainAmount, damageRate, burnType: BurnType.Another);
            draining = true;
        }
    }
}