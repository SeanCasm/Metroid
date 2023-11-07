using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game;
using PathCreation.Examples;
using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Enemies.IA
{
    public class SporeAI : Boss
    {
        [Header("Animation settings")]
        [SerializeField] UnityEvent<bool> onBehaviourChange;
        [SerializeField] PathFollower pathFollower;
        [SerializeField] BossHealth health;
        [SerializeField] Pool bulletPool;
        private float closedTime;
        private float elapsedTime = 0f;
        private int actualTime, attackCount;
        private Animator anim;
        private AudioSource audioSource;
        private AnimState animState = AnimState.Closed;
        private Vector3 initialPosition;
        private List<float> times = new();
        private new void Start()
        {
            base.Start();
            CreateBehaviour();
            anim = GetComponent<Animator>();
            audioSource = GetComponent<AudioSource>();
            initialPosition = transform.position;
        }
        void Update()
        {
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= closedTime && animState == AnimState.Closed)
                Open();
        }
        public void StartAttack()
        {
            anim.SetTrigger("Attack");
            animState = AnimState.Attack;
            CancelInvoke();
        }
        private void Animation_Attack()
        {
            int poolSize = bulletPool.PoolSize;
            float angle = 360 / poolSize * 2;
            for (int i = 1; i <= poolSize / 2; i++)
            {
                GameObject bullet = bulletPool.ActiveNextPoolObject();
                var weapon = bullet.GetComponent<Weapon>();
                weapon.direction = Quaternion.Euler(0, 0, angle * i) * Vector2.right;
                weapon.transform.eulerAngles = new Vector3(0, 0, angle * i);
            }
            attackCount++;
        }
        private void Animation_CheckAttack()
        {
            if (attackCount >= 2)
            {
                attackCount = 0;
                Close();
            }
        }
        private void CreateBehaviour()
        {
            for (int i = 0; i < 5; i++)
                times.Add(Random.Range(2, 3 + 1));

            closedTime = times[0];
        }
        private void Open()
        {
            onBehaviourChange?.Invoke(true);
            anim.SetTrigger("Open");
            animState = AnimState.Opened;
            audioSource?.Play();
            pathFollower.speed = .5f;
            Invoke(nameof(Close), 3);
        }
        private void Close()
        {
            anim.SetTrigger("Close");
            onBehaviourChange?.Invoke(false);
            actualTime++;
            if (actualTime >= times.Count)
                actualTime = 0;
            closedTime = times[actualTime];
            elapsedTime = 0;
            pathFollower.speed = 1;
            animState = AnimState.Closed;
        }
        private enum AnimState
        {
            Closed, Opened, Attack
        }
    }
}
