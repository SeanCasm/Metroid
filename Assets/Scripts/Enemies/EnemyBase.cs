using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.UI;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class EnemyBase : MonoBehaviour
    {
        [Header("Enemy settings")]
        [SerializeField] protected float speed;
        [SerializeField] protected bool detectPlayer;
        public Animator anim { get; set; }
        public Rigidbody2D rigid { get; set; }
        protected EnemyHealth enemyHealth;
        protected PlayerDetector pDetect;
        protected bool isVisible, isSubscribed;
        protected float currentSpeed { get; set; }
        protected void Awake()
        {
            if (detectPlayer) pDetect = GetComponentInChildren<PlayerDetector>();
            anim = GetComponent<Animator>();
            enemyHealth = GetComponentInChildren<EnemyHealth>();
            rigid = GetComponent<Rigidbody2D>();
            currentSpeed = speed;
        }
        protected void OnEnable()
        {
            if (!isSubscribed)
            {
                OnBecameInvisible();
                Pause.onGamePause += SetBehaviour;
                isSubscribed = true;
            }
        }
        protected void OnDestroy()
        {
            Pause.onGamePause -= SetBehaviour;
        }
        private void SetBehaviour(bool value)
        {
            if (isVisible)
            {
                if (!enemyHealth.freezed && value)
                    SetVisible();
                else if (!enemyHealth.freezed && !value)
                    SetInvisible();
            }
        }
        private void SetVisible()
        {
            anim.enabled = true;
        }
        private void SetInvisible()
        {
            anim.enabled = false;
        }
        public void OnBecameInvisible()
        {
            isVisible = false;
            if (!enemyHealth.freezed)
                SetInvisible();
        }
        public void OnBecameVisible()
        {
            isVisible = true;

            if (!enemyHealth.freezed)
                SetVisible();
        }
    }
}