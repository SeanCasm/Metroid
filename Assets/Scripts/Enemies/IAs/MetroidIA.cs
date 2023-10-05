using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player.Health;
using UnityEngine;
namespace MetroidDX.Enemies.IA
{
    public class MetroidIA : EnemyBase
    {
        [Header("Configuration")]
        [SerializeField] float damageDelay;
        [SerializeField] float sideRotation, catchRadius;
        [SerializeField] int drainAmount = 1;
        [SerializeField] Transform catchPlayer;
        [SerializeField] LayerMask playerLayer;
        [SerializeField] Collider2D hurtbox;
        private bool onPlayer, followPlayer;
        public bool canCheck { get; set; }
        private PlayerHealth pHealth;
        private new void Awake()
        {
            base.Awake();
            pHealth = FindObjectOfType<PlayerHealth>();
            anim.speed = 0;
        }
        private new void OnEnable()
        {
            base.OnEnable();
            pDetect.OnDetection += EnableComp;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= EnableComp;
        }
        private void Update()
        {
            if (canCheck && Time.timeScale > 0)
            {
                var hit = Physics2D.OverlapCircle(catchPlayer.position, catchRadius, playerLayer);
                onPlayer = hit != null;
                if (onPlayer && !IsInvoking(nameof(Damage)))
                {
                    hurtbox.isTrigger = true;
                    InvokeRepeating(nameof(Damage), damageDelay, damageDelay);
                    anim.SetFloat("Anim speed", 2f);
                }
                else if (!onPlayer)
                {
                    hurtbox.isTrigger = false;
                    CancelInvoke(nameof(Damage));
                    anim.SetFloat("Anim speed", 1f);
                }

                if ((pDetect.detected || followPlayer) && !onPlayer)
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
                    transform.rotation = Quaternion.Euler(0, 0, 0);
                    transform.position = pDetect.GetPlayerTransformCenter();
                }
            }
        }
        private void EnableComp()
        {
            anim.speed = 1;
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
            CancelInvoke();
        }
        void Damage()
        {
            enemyHealth.Take(-drainAmount / 2);
            pHealth.TakeByDrain(drainAmount);
        }
    }
}