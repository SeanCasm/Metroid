using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Enemies.IA
{
    public class SporeAI : Boss
    {
        [Header("Animation settings")]
        [SerializeField] float minOpenTime, maxOpenTime;
        [SerializeField] float openedTime;
        [SerializeField] UnityEvent<bool> onBehaviourChange;
        [SerializeField] SpriteRenderer[] tails;
        private float closedTime;
        private float currentTime = 0f;
        private int actualTime;
        private Animator anim;
        private AudioSource audioSource;
        private SpriteRenderer spriteRenderer;
        private AnimState animState = AnimState.Closed;
        private Vector3 initialPosition;
        private Rigidbody2D rigid;
        private List<float> times = new List<float>();
        private new void Start()
        {
            base.Start();
            CreateBehaviour();

            spriteRenderer = GetComponent<SpriteRenderer>();
            rigid = GetComponent<Rigidbody2D>();
            anim = GetComponent<Animator>();
            audioSource = GetComponent<AudioSource>();
            initialPosition = transform.position;
        }
        void Update()
        {
            if (currentTime >= closedTime && animState == AnimState.Closed)
            {
                onBehaviourChange?.Invoke(true);
                anim.SetTrigger("Open");
                animState = AnimState.Opened;
                audioSource?.Play();
                Invoke(nameof(Close), openedTime);
            }
            else if (currentTime != closedTime && animState == AnimState.Closed)
            {
            }
        }
        private void CreateBehaviour()
        {
            for (int i = 0; i < 5; i++)
                times.Add(Random.Range(minOpenTime, maxOpenTime));

            closedTime = times[0];
        }
        private void Close()
        {
            anim.SetTrigger("Close");
            onBehaviourChange?.Invoke(false);
            actualTime++;
            if (actualTime >= times.Count)
                actualTime = 0;
            closedTime = times[actualTime];
        }
        private void Move()
        {
            rigid.bodyType = RigidbodyType2D.Dynamic;
            currentTime = 0;
            animState = AnimState.Closed;
        }
        private enum AnimState
        {
            Closed, Opened
        }
    }
}
