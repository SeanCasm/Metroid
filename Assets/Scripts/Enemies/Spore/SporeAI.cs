using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Enemies.IA
{
    public class SporeAI : Boss
    {
        [Header("Animation settings")]
        [SerializeField] UnityEvent<bool> onBehaviourChange;
        [SerializeField] BossHealth health;
        private float elapsedTime = 0f;
        private Animator anim;
        private AudioSource audioSource;
        private AnimState animState = AnimState.Closed;
        private new void Start()
        {
            base.Start();
            anim = GetComponent<Animator>();
            audioSource = GetComponent<AudioSource>();
        }
        void Update()
        {
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= 3 && animState == AnimState.Closed)
                Open();
        }
        public void StartAttack()
        {
            anim.SetTrigger("Attack");
            animState = AnimState.Attack;
            CancelInvoke();
        }
        private void Animation_Opened()
        {
            Invoke(nameof(Close), 4);
        }
        private void Animation_Closed()
        {
            elapsedTime = 0;
        }
        private void Open()
        {
            onBehaviourChange?.Invoke(true);
            anim.SetTrigger("Open");
            animState = AnimState.Opened;
            audioSource?.Play();
        }
        private void Close()
        {
            anim.SetTrigger("Close");
            onBehaviourChange?.Invoke(false);
            animState = AnimState.Closed;
            elapsedTime = 0;
        }
        private enum AnimState
        {
            Closed, Opened, Attack
        }
    }
}
