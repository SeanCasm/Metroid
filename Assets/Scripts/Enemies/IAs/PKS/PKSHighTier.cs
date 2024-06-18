using System.Collections;
using MetroidDX.Game.Scenario;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class PKSHighTier : Boss
    {
        [SerializeField] float speed = 1;
        [SerializeField] AttackState attackState = AttackState.Follow;
        Rigidbody2D rigid;
        float currentSpeed;
        bool shootInitialized;
        Animator animator;
        private new void Start()
        {
            base.Start();
            rigid = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            Init();
        }
        private void Update()
        {
            // Vector2 position = transform.position;
            switch (attackState)
            {
                case AttackState.Follow:
                    break;
                case AttackState.Hide:
                    break;
            }

        }
        void Init()
        {
            currentSpeed = speed;
        }
        public override void OnDeath()
        {
            attackState = AttackState.Death;
            animator.enabled = false;
            currentSpeed = 0;
            base.OnDeath();
        }
        private enum AttackState
        {
            Follow, Hide, Death
        }
    }
}