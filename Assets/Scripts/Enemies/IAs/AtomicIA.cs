using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class AtomicIA : EnemyBase
    {
        [SerializeField] float fadeSpeed;
        [SerializeField] float distanceToExplode;
        [SerializeField] float movementArea = 2f;
        [SerializeField] Material explosionMaterial;
        private SpriteRenderer spriteRenderer;
        private Vector2 currentDirection;
        private List<PatrolMovement> movement = new();
        private Vector3 initialPos;
        private int movementIndex;
        private struct PatrolMovement
        {
            public Vector3 Dir { get; private set; }
            public float Time { get; private set; }
            public PatrolMovement(Vector3 dir, float time)
            {
                Dir = dir;
                Time = time;
            }
        }
        private new void Awake()
        {
            base.Awake();
            initialPos = transform.position;
            spriteRenderer = GetComponent<SpriteRenderer>();
            for (int i = 0; i < 10; i++)
            {
                Vector3 pos = Random.insideUnitCircle;
                var dir = (initialPos + pos - transform.position).normalized;
                float time = Random.Range(2, 3);
                PatrolMovement p = new(dir, time);
                movement.Add(p);
            }
            currentDirection = movement[0].Dir;
            InvokeRepeating(nameof(NewPatrolMove), movement[0].Time, movement[0].Time);
        }
        private void Update()
        {
            if (pDetect.IsDetected)
            {
                float distance = Vector2.Distance(pDetect.GetPlayerTransformCenter(), transform.position);
                currentDirection = (pDetect.GetPlayerTransformCenter() - transform.position).normalized;
                if (distance <= distanceToExplode && CurrentSpeed == speed)
                {
                    StartCoroutine(nameof(Explode));
                    CurrentSpeed /= 2;
                }
            }
            else
            {
                float distance = Vector2.Distance(transform.position, initialPos);
                if (distance >= movementArea)
                    currentDirection = (initialPos - transform.position).normalized;

            }
        }
        void FixedUpdate()
        {
            base.SetVelocity(currentDirection * speed);
        }
        private IEnumerator Explode()
        {
            float i = 3;
            float d = fadeSpeed * 1.5f;
            spriteRenderer.material = explosionMaterial;
            while (i > 0)
            {
                spriteRenderer.material.SetFloat("_Fade", .2f);
                yield return new WaitForSeconds(fadeSpeed);
                spriteRenderer.material.SetFloat("_Fade", 1f);
                yield return new WaitForSeconds(fadeSpeed);
                if (i <= 1)
                    fadeSpeed = d;
                i -= Time.deltaTime + fadeSpeed * 2;
            }
            base.SetVelocity(Vector2.zero);
            enemyHealth.Take(999);
        }
        void NewPatrolMove()
        {
            currentDirection = movement[movementIndex].Dir;
            movementIndex++;
            if (movementIndex == movement.Count - 1)
                movementIndex = 0;
        }
    }
}
