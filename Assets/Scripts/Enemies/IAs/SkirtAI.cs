using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class SkirtAI : EnemyBase
    {
        [SerializeField] float checkDistance = .08f, damageRate = .1f;
        [SerializeField] Transform body;
        [SerializeField] LinearInterpolation linearInterpolation;
        [SerializeField] List<Transform> tail = new();
        private State state = State.Idle;
        private bool playerCatched;
        private int tailCount;
        Vector2 initialPosition;
        Vector3 initialEulers;
        private void Start()
        {
            body.SetParent(null);
            InitTail();
            initialEulers = transform.eulerAngles;
            pDetect.transform.SetParent(null);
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

            if (playerCatched)
                return;
            pDetect.Pause = true;
            state = State.Move;
            StartCoroutine(nameof(Move));
        }

        IEnumerator Move()
        {
            Vector2 target = pDetect.GetPlayerTransformCenter();
            float distance = ResetDistance(target);
            float tailBatch = 0;
            transform.rotation = Utilities.LookAtDirection(target, transform.position);
            linearInterpolation.StartTransformInterpolation(initialPosition, target, 1);
            while (distance > .01f)
            {
                distance = Vector2.Distance(transform.position, target);
                yield return null;
                tailBatch = IncrementBatch(tailBatch, transform.position, true);
                TryCatchPlayer();
                if (playerCatched)
                {
                    linearInterpolation.InterruptTransformInterpolation();
                    break;
                }
            }
            distance = ResetDistance(initialPosition);
            tailBatch = 0;
            linearInterpolation.StartTransformInterpolation(target, initialPosition, 1);
            while (distance > .01f)
            {
                distance = Vector2.Distance(transform.position, initialPosition);
                yield return null;
                tailBatch = IncrementBatch(tailBatch, transform.position, false);
            }

            if (playerCatched)
                StartCoroutine(nameof(HurtPlayer));
            else
                MovementCompleted();
            state = State.Idle;
            transform.eulerAngles = initialEulers;
        }
        void MovementCompleted()
        {
            pDetect.Pause = false;
        }
        float ResetDistance(Vector2 target)
        {
            return Vector2.Distance(transform.position, target);
        }
        float IncrementBatch(float tailBatch, Vector2 position, bool enableTail)
        {
            tailBatch += Time.deltaTime;
            if (tailBatch >= .08f)
            {
                if (enableTail)
                    EnableTail(position);
                else
                    DisableTail();
                tailBatch = 0;
            }
            return tailBatch;
        }
        private void InitTail()
        {
            tail.ForEach(t => t.SetParent(null));
        }
        private void EnableTail(Vector2 position)
        {
            tail[tailCount].position = position;
            tail[tailCount].gameObject.SetActive(true);
            tailCount++;
            if (tailCount == tail.Count)
                tailCount = tail.Count - 1;
        }
        private void DisableTail()
        {
            tail[tailCount].gameObject.SetActive(false);
            tailCount--;
            if (tailCount <= 0)
                tailCount = 0;
        }
        private void LateUpdate()
        {
            Anim.SetBool("Attack", state != State.Idle);
        }
        private void TryCatchPlayer()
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
            playerCatched = false;
            Invoke(nameof(MovementCompleted), 3);
        }
        IEnumerator HurtPlayer()
        {
            float time = 2;
            pDetect.Health.TakeByBurn(1, damageRate, 2);
            yield return new WaitForSeconds(time);
            DropPlayer();
        }
        private void OnDestroy()
        {
            tail.ForEach(item => Destroy(item.gameObject));
            Destroy(body.gameObject);
        }
        private enum State
        {
            Move, Idle
        }
    }
}
