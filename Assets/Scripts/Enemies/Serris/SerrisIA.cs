using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.Enemy.Utils;
using PathCreation.Examples;
using UnityEngine;
namespace MetroidDX.Enemy.IA
{
    public class SerrisIA : Boss
    {
        #region Properties
        [SerializeField] List<SpriteRenderer> bodyRenderers = new List<SpriteRenderer>();
        [SerializeField] List<PathFollower> bodyPaths = new List<PathFollower>();
        [SerializeField] List<PathFollower> bodyPathsWithHead = new List<PathFollower>();
        [SerializeField] int boostCount;
        [SerializeField] float timeOffsetBodyParts, timeOffsetHead, rageSpeed;
        [SerializeField] Animator head, body;
        private PathFollower path;
        public bool invulnerable { get; private set; }
        float idleSpeed;
        private int damageCount;
        public int bodyPartDeadCount { get; set; }
        public int DamageCount
        {
            get
            {
                return damageCount;
            }
            set
            {
                damageCount = value;
                if (damageCount == boostCount && !invulnerable)
                {
                    invulnerable = true;
                    Invoke("StopBoost", Random.Range(3, 6));
                    SpeedSwapper(rageSpeed);
                    OnRage?.Invoke();
                }
            }
        }
        public System.Action OnRage, OutRage;
        bool headDelayed;
        #endregion
        private void Awake()
        {
            path = GetComponent<PathCreation.Examples.PathFollower>();
            path.speed = 0;
            damageCount = 0;
            StartCoroutine(WaitToHead());
            Invoke("HeadSpeedDelay", timeOffsetHead);
        }
        new void Start()
        {
            base.Start();
        }
        #region Serris initialization
        private void HeadSpeedDelay()
        {
            idleSpeed = path.speed = 2.5f;
            headDelayed = true;
        }
        private void SetBodyParts()
        {
            bodyPaths.ForEach(item =>
            {
                item.pathCreator = path.pathCreator;

            });
            StartCoroutine(EnableSpeed());
        }
        IEnumerator WaitToHead()
        {
            while (!headDelayed)
            {
                yield return null;
            }
            SetBodyParts();
        }
        IEnumerator EnableSpeed()
        {
            int count = 0;
            while (count < bodyPaths.Count)
            {
                yield return new WaitForSeconds(timeOffsetBodyParts);
                bodyPaths[count].speed = this.path.speed;
                count++;
            }
        }
        #endregion
        public void ApplyDeadBodyPart()
        {
            bodyPartDeadCount++;
            if (bodyPartDeadCount >= 7)
                StartCoroutine(nameof(Dissolve));
        }
        private void LateUpdate()
        {
            head.SetBool("Injured", invulnerable);
            body.SetBool("Injured", invulnerable);
        }
        void SpeedSwapper(float amount)
        {
            path.speed = amount;
            bodyPaths.ForEach(item =>
            {
                item.speed = amount;
            });
        }
        void StopBoost()
        {
            invulnerable = false;
            damageCount = 0;
            SpeedSwapper(idleSpeed);
            OutRage?.Invoke();
        }
        new public void OnDeath()
        {
            Instantiate(DropManager.instance.reloadAll, GameObject.FindWithTag("Respawn").transform.position, Quaternion.identity, null);
            Destroy(gameObject);
            base.OnDeath();
        }
        IEnumerator Dissolve()
        {
            float fade = 1;
            foreach (var item in bodyPathsWithHead)
                item.speed = 0;

            while (fade > 0)
            {
                float localFade = fade -= Time.deltaTime;
                foreach (SpriteRenderer sprite in bodyRenderers)
                    sprite.material.SetFloat("_Fade", localFade);
                yield return null;
            }
            OnDeath();
        }
    }
}
