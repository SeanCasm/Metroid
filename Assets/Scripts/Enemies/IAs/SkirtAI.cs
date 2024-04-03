using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class SkirtAI : EnemyBase
    {
        [SerializeField] Transform body;
        [SerializeField] float checkDistance = .08f;
        [SerializeField] List<GameObject> tail = new();
        [SerializeField] bool repeatHide;
        [SerializeField] float delay;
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
            if (repeatHide)
                StartCoroutine("Move");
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
        IEnumerator Move()
        {
            yield return new WaitForSeconds(delay);
            float distance = .32f;
            float t = 0;
            bool startPos = true;
            Vector2 currentStart = transform.position;
            Vector2 currentEnd = new(transform.position.x, transform.position.y + distance);
            while (true)
            {
                if (pDetect.Detected || playerCatched)
                    continue;
                Vector2 newStart = startPos ? currentStart : currentEnd;
                Vector2 newEnd = !startPos ? currentStart : currentEnd;
                Vector2 newPos = Vector2.Lerp(newStart, newEnd, t);
                transform.position = newPos;
                yield return null;
                t += Time.deltaTime;
                if (t >= 3)
                {
                    pDetect.detector.enabled = !pDetect.detector.enabled;
                    startPos = !startPos;
                    t = 0;
                    yield return new WaitForSeconds(2);
                }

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
