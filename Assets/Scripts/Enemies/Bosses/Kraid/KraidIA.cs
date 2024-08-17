using System;
using MetroidDX.Data;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class KraidAI : Boss
    {
        [SerializeField] Transform move, target;
        [SerializeField] Animator head, arms, feets;
        [SerializeField] AudioClip roarClip;
        private AudioSource audioPlayer;
        private bool towardsPlayer, moving, backwards, attack;
        private int patternIndex;
        AttackState[] attackPattern = new AttackState[6];
        AttackState currentAttack;
        float initialPosition, targetPosition;
        new void Start()
        {
            base.Start();
            if (!RuntimeData.instance.HasElementDestroyed(id))
            {
                initialPosition = move.position.x;
                audioPlayer = GetComponent<AudioSource>();
                if (roarClip != null) audioPlayer.clip = roarClip;

                InitPattern();
            }
        }
        private void Update()
        {
            if (moving)
            {
                bool targetReached = Mathf.Abs(targetPosition + .16f - move.position.x) < .1f;
                if (targetReached && towardsPlayer && !backwards)
                {
                    towardsPlayer = false;
                    attack = true;
                }
                else if (targetReached && !towardsPlayer && backwards)
                {
                    backwards = false;
                    Invoke(nameof(StopGoingBackwards), 2);
                }
            }
        }
        public void StartGoingBackwards()
        {
            backwards = true;
            attack = false;
            targetPosition = initialPosition;
        }
        void StopGoingBackwards()
        {
            moving = false;
            UpdateAttack();
        }
        public void UpdateAttack()
        {
            if (moving)
                return;
            backwards = false;
            patternIndex++;
            if (patternIndex == 6)
                patternIndex = 0;
            currentAttack = attackPattern[patternIndex];

            if (attackPattern[patternIndex] == AttackState.Hit)
                SwordAttack();
        }
        void InitPattern()
        {
            attackPattern[0] = AttackState.Hit;
            attackPattern[1] = AttackState.Shoot;
            attackPattern[2] = AttackState.Hit;

            attackPattern[5] = AttackState.Shoot;
            currentAttack = AttackState.Hit;
            Array states = Enum.GetValues(typeof(AttackState));
            for (int i = 3; i < 4; i++)
            {
                AttackState attack = (AttackState)states.GetValue(UnityEngine.Random.Range(0, 2));
                attackPattern[i] = attack;
            }
            Invoke(nameof(SwordAttack), 3);
        }
        void SwordAttack()
        {
            moving = towardsPlayer = true;
            targetPosition = target.position.x;
        }
        private void LateUpdate()
        {
            feets.SetBool("Front", moving && towardsPlayer && !backwards);
            feets.SetBool("Back", moving && !towardsPlayer && backwards);
            arms.SetBool("Attack", currentAttack == AttackState.Hit && moving && attack);
            arms.SetBool("Shoot", currentAttack == AttackState.Shoot && !moving);
        }
        public override void OnDeath()
        {
            var animators = GetComponentsInChildren<Animator>();
            foreach (var item in animators)
                item.enabled = false;

            head.enabled = true;
            if (audioPlayer.isPlaying)
                audioPlayer.Stop();

            Roar();
            base.OnDeath();
        }
        public void Roar()
        {
            head.SetTrigger("Damaged");
            audioPlayer.clip = roarClip;
            audioPlayer.Play();
        }
        private enum AttackState
        {
            Shoot, Hit
        }
    }
}