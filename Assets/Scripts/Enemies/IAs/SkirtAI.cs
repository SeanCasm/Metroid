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
        private int count = 0;
        float dis = 0;
        Vector2 initialPosition, target;
        Vector3 eulers;
        private void Start()
        {
            body.SetParent(null);
            eulers = transform.eulerAngles;
            pDetect.transform.SetParent(null);
            for (int i = 0; i < tail.Count; i++)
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
            transform.rotation = Utilities.LookAtDirection(target, transform.position);
            StartCoroutine(nameof(UpdateCoroutine));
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
        private IEnumerator UpdateCoroutine()
        {
            while (state != State.Idle)
            {
                float s = speed * Time.deltaTime;
                transform.position = Vector2.MoveTowards(transform.position, target, s);
                dis += s;
                if (dis >= checkDistance && state == State.Moving)
                {
                    DrawTail();
                    dis = 0;
                }
                else
                if (dis >= checkDistance && state == State.Backwards)
                {
                    EraseTail();
                    dis = 0;
                }
                CatchPlayer();
                CheckTarget();
                CheckInitialTarget();
                yield return null;
            }
        }
        private void DrawTail()
        {
            Transform tailPos = tail[count].transform;
            tail[count].SetActive(true);
            tailPos.position = new(transform.position.x, transform.position.y);
            count++;
            if (count == tail.Count)
                count = tail.Count - 1;
        }
        private void EraseTail()
        {
            tail[count].SetActive(false);
            count--;
            if (count <= 0)
                count = 0;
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
                if (playerCatched)
                    StartCoroutine(nameof(HurtPlayer));

                transform.eulerAngles = eulers;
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
                pDetect.Controller.CatchByEnemy(true, transform);
                playerCatched = true;
            }
        }
        private void DropPlayer()
        {
            pDetect.Controller.CatchByEnemy(false);
            pDetect.detector.enabled = false;
            Invoke(nameof(Enable), 3);
        }
        private void Enable()
        {
            pDetect.detector.enabled = true;
        }
        IEnumerator HurtPlayer()
        {
            float time = 2;
            while (time > 0)
            {
                pDetect.Health.TakeByDrain(1);
                for (int i = 0; i < 4; i++)
                {
                    yield return new WaitForEndOfFrame();
                    time -= Time.deltaTime;
                }
            }
            DropPlayer();
        }
        private void OnDestroy()
        {
            tail.ForEach(item => Destroy(item));
        }
        private enum State
        {
            Moving, Idle, Backwards
        }
    }
}
