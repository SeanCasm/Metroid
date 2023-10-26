using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.IA
{
    public class SkirtAI : EnemyBase
    {
        [SerializeField] Transform body;
        [SerializeField] float checkDistance = .08f;
        [SerializeField] List<GameObject> tail = new();
        private State state = State.Idle;
        private bool playerCatched;
        private int count = 1;
        Vector2 initialPosition, target;
        private void Start()
        {
            body.SetParent(null);
            pDetect.transform.SetParent(null);
            tail[0].transform.SetParent(null);
            for (int i = 1; i < tail.Count; i++)
            {
                tail[i].transform.SetParent(null);
                tail[i].SetActive(false);
            }
            initialPosition = transform.position;
        }
        private new void OnEnable()
        {
            pDetect.OnDetection += StartMovingToPlayer;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= StartMovingToPlayer;
        }
        private void StartMovingToPlayer()
        {
            if (state != State.Idle)
                return;
            state = State.Moving;
            target = pDetect.GetPlayerTransformCenter();
            StartCoroutine(nameof(Update));
        }
        private void CheckTarget()
        {
            if (state != State.Moving)
                return;

            float distance = Vector2.Distance(transform.position, target);
            if (distance <= .001f)
            {
                state = State.Backwards;
                target = initialPosition;
            }
        }
        private IEnumerator Update()
        {
            StartCoroutine(nameof(DrawTail));
            while (state != State.Idle)
            {
                transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);
                CatchPlayer();
                CheckTarget();
                CheckInitialTarget();
                yield return null;
            }
        }
        private IEnumerator DrawTail()
        {
            while (state != State.Idle)
            {
                if (state == State.Moving)
                {
                    Transform tailPos = tail[count].transform;
                    float distance = transform.position.x - tailPos.position.x;
                    distance = Mathf.Abs(distance);
                    if (distance <= checkDistance / 3 && count < tail.Count)
                    {
                        tail[count].SetActive(true);
                        tailPos.position = new(tailPos.position.x, transform.position.y);
                        count++;
                        if (count == tail.Count)
                            count--;
                    }
                }
                else
                {
                    Transform tailPos = tail[count].transform;
                    float distance = Vector2.Distance(transform.position, tailPos.position);
                    if (distance <= checkDistance && count >= 1)
                    {
                        tail[count].SetActive(false);
                        count--;
                        if (count == 0)
                            count = 1;
                    }
                }
                yield return null;
            }
        }

        private void LateUpdate()
        {
            anim.SetBool("Attack", state != State.Idle);
        }
        private void CheckInitialTarget()
        {
            if (state != State.Backwards)
                return;
            float distance = Vector2.Distance(transform.position, initialPosition);
            if (distance <= .01f)
            {
                playerCatched = false;
                state = State.Idle;
                target = transform.position;
            }
        }
        private void CatchPlayer()
        {
            float playerDistance = Vector2.Distance(transform.position, pDetect.GetPlayerTransformCenter());
            if (playerDistance <= checkDistance && !playerCatched)
            {
                pDetect.Controller.Freeze(true);
                playerCatched = true;
            }
        }

        private enum State
        {
            Moving, Idle, Backwards
        }
    }
}
