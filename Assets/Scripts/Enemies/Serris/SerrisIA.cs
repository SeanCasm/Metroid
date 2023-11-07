using System.Collections;
using MetroidDX.Game;
using MetroidDX.Player;
using PathCreation;
using PathCreation.Examples;
using UnityEngine;
namespace MetroidDX.Enemies.IA
{
    public class SerrisIA : Boss
    {
        #region Properties
        [SerializeField] State state = State.Meander;
        [SerializeField] PathFollower pathFollower;
        [SerializeField] PathCreator curvePath;
        [SerializeField] PathFollower[] tailPath;
        [SerializeField] float speed = 2;
        [SerializeField] Transform maxHeigh, minHeigh;
        [SerializeField] Transform linePathPointLeft, linePathPointRight;
        PlayerController player;
        private int count = 0;
        GameObject disabler;
        private State nextState = State.None;
        Rigidbody2D rigid;
        #endregion
        private void Start()
        {
            rigid = GetComponent<Rigidbody2D>();
            player = FindObjectOfType<PlayerController>();
            Init();
        }
        private void FixedUpdate()
        {
            if (state == State.Attack)
            {
                rigid.velocity = new(transform.localScale.x * speed * -1, 0);
            }
        }
        void Init()
        {
            switch (state)
            {
                case State.Meander:
                    pathFollower.pathCreator = curvePath;
                    pathFollower.speed = speed;
                    StartCoroutine(nameof(SetTailPosition), pathFollower.pathCreator);
                    break;
                case State.Attack:
                    Attack();
                    StartCoroutine(nameof(SetTailPosition), null);
                    break;
                case State.Rage:
                    Rage();
                    break;
            }
        }
        private void MoveToLinePath()
        {
            int side = Random.Range(0, 2);
            float altitude = player.TransformCenter.y;
            if (side == 0)
            {
                Vector2 newPos = new(linePathPointLeft.position.x, altitude);
                Vector2 scale = new(-1, 1);
                transform.position = newPos;
                transform.localScale = scale;
                MoveTailToLinePath(newPos, scale);
            }
            else
            {
                Vector2 newPos = new(linePathPointRight.position.x, altitude);
                Vector2 scale = new(1, 1);
                transform.position = newPos;
                transform.localScale = scale;
                MoveTailToLinePath(newPos, scale);
            }

        }
        private void MoveTailToLinePath(Vector2 position, Vector2 scale)
        {
            for (int i = 0; i < tailPath.Length; i++)
            {
                tailPath[i].transform.position = position;
                tailPath[i].transform.localScale = scale;
            }
        }
        private void Attack()
        {
            MoveToLinePath();
        }
        private void Rage()
        {
            speed += .2f;
            if (speed >= 4)
                speed = 4;
            pathFollower.speed = speed;
            MoveToLinePath();
        }

        //TODO: Draw correctly Serri's tail
        IEnumerator SetTailPosition(PathCreator path)
        {
            for (int i = 0; i < tailPath.Length; i++)
            {
                tailPath[i].transform.SetParent(null);
                tailPath[i].pathCreator = path;
            }

            for (int i = 0; i < tailPath.Length; i++)
            {
                float time = .16f / speed;
                yield return new WaitForSeconds(time);
                tailPath[i].speed = pathFollower.speed;
            }
        }
        private void SetAttackPath()
        {
            count = 0;
            Attack();
        }
        private void SetRagePath()
        {
            count = 0;
            Rage();
        }
        private void SetDefaultPath()
        {
            count = 0;
            pathFollower.pathCreator = curvePath;
            StartCoroutine(nameof(SetTailPosition), curvePath);
            enabled = true;
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.name.Contains("disabler"))
            {
                disabler = other.gameObject;
                disabler.SetActive(false);
                Invoke(nameof(EnableDisabler), 1);
                if (state == State.Meander && nextState == State.None)
                {
                    count++;
                    if (count == 2)
                    {
                        StopMovement();
                        Invoke(nameof(SetAttackPath), 2f);
                    }
                }
                else if (nextState == State.Attack)
                {
                    count = 0;
                    StopMovement();
                    Invoke(nameof(SetAttackPath), 2f);
                }
                else if (state == State.Attack)
                {
                    count++;
                    if (count == 3)
                    {
                        StopMovement();
                        Invoke(nameof(SetDefaultPath), 2f);
                    }
                }
                else if (state == State.Rage)
                {
                    count++;
                    if (count == 3)
                    {
                        StopMovement();
                        Invoke(nameof(SetDefaultPath), 2f);
                    }
                }
            }
        }
        void StopMovement()
        {
            for (int i = 0; i < tailPath.Length; i++)
            {
                tailPath[i].pathCreator = null;
                pathFollower.pathCreator = null;
            }
        }
        void EnableDisabler()
        {
            disabler.SetActive(true);
        }
        private void LateUpdate()
        {
            head.SetBool("Injured", state == State.Rage);
            body.SetBool("Injured", state == State.Rage);
        }
        public void OnDamage()
        {
            count++;
            if (count == 3 && state == State.Meander)
                nextState = State.Attack;
            else if (count == 3 && state == State.Attack)
                state = State.Rage;
        }
        new public void OnDeath()
        {
            StopMovement();
            Instantiate(DropManager.instance.reloadAll, minHeigh.position, Quaternion.identity, null);
            Destroy(gameObject);
            base.OnDeath();
        }
        private enum State
        {
            Attack, Meander, Rage, None
        }
    }
}
