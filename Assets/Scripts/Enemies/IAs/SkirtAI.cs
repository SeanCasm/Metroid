using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class SkirtAI : EnemyBase
    {
        [SerializeField] float checkDistance = .08f, damageRate = .1f;
        [SerializeField] float timeToReachTarget = .1f;
        [SerializeField] Transform body;
        [SerializeField] List<Transform> tail = new();
        private State state = State.Idle;
        private bool isPlayerCatched;
        private int tailCount;
        Vector2 initialPosition;
        Vector3 initialEulers;
        private void Awake()
        {
            base.Awake();
            Init();
        }
        private new void OnEnable()
        {
            pDetect.OnDetection += StartMovingToPlayer;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= StartMovingToPlayer;
        }
        private void Update()
        {
            if (pDetect.IsDetected && !isPlayerCatched)
            {
                float distance = Vector2.Distance(transform.position, pDetect.GetPlayerTransformCenter());
                if (distance < .01f)
                {
                    Rigid.velocity = Vector2.zero;
                    TryCatchPlayer();
                }
            }
        }
        void Init()
        {
            CurrentSpeed = 0;
            body.SetParent(null);
            InitTail();
            initialEulers = transform.eulerAngles;
            pDetect.transform.SetParent(null);
            initialPosition = transform.position;
        }
        private void StartMovingToPlayer()
        {
            if (state != State.Idle)
                return;

            if (isPlayerCatched)
                return;

            Vector2 target = pDetect.GetPlayerTransformCenter();
            float maxDistance = pDetect.CheckRatio;
            Vector3 velocity = Utilities.ParabolicThrow(transform, target, maxDistance, maxDistance, timeToReachTarget);
            Rigid.velocity = velocity;
            state = State.Move;
            pDetect.Pause = true;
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
            if (playerDistance <= checkDistance && !isPlayerCatched)
            {
                pDetect.Controller.CatchByEnemy(true, transform);
                isPlayerCatched = true;
            }
        }
        private void DropPlayer()
        {
            pDetect.Controller.CatchByEnemy(false);
            isPlayerCatched = false;
            Invoke(nameof(MovementCompleted), 3);
        }
        IEnumerator HurtPlayer()
        {
            float time = 2;
            Burn burn = new(gameObject.GetInstanceID(), BurnType.Another);
            pDetect.Health.TakeByBurn(1, damageRate, burn, time);
            yield return new WaitForSeconds(time);
            DropPlayer();
        }
        private void OnDestroy()
        {
            for (int i = 0; i < tail.Count; i++)
                Destroy(tail[i].gameObject);
            Destroy(body.gameObject);
        }
        private enum State
        {
            Move, Idle
        }
    }
}
