using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using PathCreation;
using PathCreation.Examples;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.PlayerLoop;
namespace MetroidDX.Enemies.IA
{
    public class SerrisIA : Boss
    {
        #region Properties
        [SerializeField] float speed = 2;
        [SerializeField] PathCreator[] travelPaths, attackPaths;
        [Header("Body parts references")]
        [SerializeField] PathFollower[] tailPath;
        [SerializeField] GameObject[] spykes;
        [SerializeField] SpriteRenderer[] headSprites;
        [SerializeField] UnityEvent OnRageState;
        PlayerController player;
        private PathFollower currentPathFollower;
        private PathCreator pattern;
        private int damageCount = 0, attackCount = 0;
        private float currentSpeed;
        private bool isAttacking;
        #endregion
        private void Start()
        {
            player = FindObjectOfType<PlayerController>();
            currentPathFollower = GetComponent<PathFollower>();
            transform.SetParent(null);
            currentSpeed = speed;
            for (int i = 0; i < tailPath.Length; i++)
                tailPath[i].transform.SetParent(null);
            NextMove();
        }
        private void NextMove()
        {
            foreach (var i in spykes)
                i.SetActive(false);

            if (isAttacking)
            {
                pattern?.gameObject.GetChild(0).SetActive(false);
                pattern = attackPaths[Random.Range(0, attackPaths.Length)];
                MoveAttackPath();
            }
            else
            {
                pattern?.gameObject.GetChild(0).SetActive(false);
                pattern = travelPaths[Random.Range(0, travelPaths.Length)];
            }

            currentPathFollower.pathCreator = pattern;
            currentPathFollower.Continue();
            StartCoroutine(SetTailPosition(pattern));
            Invoke(nameof(EnableTrigger), 1.55f);
        }

        void MoveAttackPath()
        {
            Vector2 newPos = new(player.TransformCenter.x, player.TransformCenter.y);
            pattern.transform.position = newPos;
        }
        void EnableTrigger()
        {
            pattern.gameObject.GetChild(0).SetActive(true);
        }
        private void Rage()
        {
            foreach (var i in spykes)
                i.SetActive(true);
            currentSpeed += .25f;
            if (currentSpeed >= 3.25f)
                currentSpeed = 3.5f;
            foreach (var item in tailPath)
                item.speed = currentSpeed;
            currentPathFollower.speed = currentSpeed;
            OnRageState?.Invoke();
            StartCoroutine(nameof(RageFade));
        }
        IEnumerator RageFade()
        {
            float timeElapsed = 0;
            float start = 0;
            float end = .6f;
            while (timeElapsed < 6)
            {
                float v = Mathf.Lerp(start, end, timeElapsed / .5f);
                print(v);
                foreach (var h in headSprites)
                    h.material.SetFloat("_Fade", v);
                timeElapsed += Time.deltaTime;
                yield return null;
                (start, end) = (end, start);
            }
            foreach (var h in headSprites)
                h.material.SetFloat("_Fade", 0);
            damageCount = 0;
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.name != "Target")
                return;
            StopMovement();
            if (isAttacking)
            {
                attackCount++;
                if (attackCount >= 2)
                {
                    isAttacking = false;
                    attackCount = -1;
                    Invoke(nameof(NextMove), 2f);
                }
                else
                {
                    Invoke(nameof(EnableMovement), 1f);
                    StartCoroutine(SetTailPosition());
                }
            }
            else
            {
                isAttacking = true;
                Invoke(nameof(NextMove), 2f);
            }
        }
        IEnumerator SetTailPosition()
        {
            yield return new WaitForSeconds(1.05f);
            for (int i = 0; i < tailPath.Length; i++)
            {
                tailPath[i].Stop();
                tailPath[i].pathCreator = currentPathFollower.pathCreator;
                if (i >= 1)
                    while (tailPath[i - 1].DistanceTravelled <= .16)
                    {
                        yield return null;
                    }
                else
                    while (currentPathFollower.DistanceTravelled <= .16)
                    {
                        yield return null;
                    }
                tailPath[i].speed = currentPathFollower.speed;
                tailPath[i].Continue();
            }
        }
        IEnumerator SetTailPosition(PathCreator path)
        {
            for (int i = 0; i < tailPath.Length; i++)
            {
                tailPath[i].Stop();
                tailPath[i].pathCreator = path;
                if (i >= 1)
                    while (tailPath[i - 1].DistanceTravelled <= .16)
                    {
                        yield return null;
                    }
                else
                    while (currentPathFollower.DistanceTravelled <= .16)
                    {
                        yield return null;
                    }
                tailPath[i].speed = currentPathFollower.speed;
                tailPath[i].Continue();
            }
        }
        void StopMovement()
        {
            currentPathFollower.Stop();
        }
        void EnableMovement()
        {
            currentPathFollower.Continue();
        }
        public void OnDamage()
        {
            damageCount++;
            if (damageCount == 5)
                Rage();
        }
        new public void OnDeath()
        {
            StopMovement();
            //TODO: update drop location
            // Instantiate(DropManager.instance.reloadAll, minHeigh.position, Quaternion.identity, null);
            base.OnDeath();
            foreach (var item in tailPath)
                Destroy(item);
            Destroy(gameObject);
        }
    }
}
