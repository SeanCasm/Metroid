using System.Collections;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class SovaAI : WallWalker
    {
        [SerializeField] float fireRate = 1.1f;
        private StaticWeaponsPool bulletPool;
        private void Start()
        {
            bulletPool = GetComponent<StaticWeaponsPool>();
        }
        private new void OnEnable()
        {
            base.OnEnable();
            pDetect.OnDetection += OnPlayerDetection;
            pDetect.OnOut += OnPlayerOut;
        }
        private new void OnDisable()
        {
            base.OnDisable();
            pDetect.OnDetection -= OnPlayerDetection;
            pDetect.OnOut -= OnPlayerOut;
        }
        private new void Update()
        {
            if (CurrentSpeed != 0)
                base.Update();
        }
        void OnPlayerDetection()
        {
            pDetect.Pause = true;
            StartCoroutine(nameof(FireTail));
            Invoke(nameof(StartCheckDetection), pDetect.Timeout);

            CurrentSpeed = speed * 2;
        }
        void OnPlayerOut()
        {
            CurrentSpeed = speed;
            StopCoroutine(nameof(FireTail));
        }
        void StartCheckDetection()
        {
            pDetect.Pause = false;
        }
        private IEnumerator FireTail()
        {
            yield return new WaitUntil(() => bulletPool.HasAnyBulletIntoPool);
            while (true)
            {
                yield return new WaitForSeconds(fireRate);
                RaycastHit2D groundHit = Physics2D.Raycast(groundUnder.position, -transform.up, floorAware, groundLayer);
                if (groundHit)
                {
                    base.PlayAttackClip();
                    var bullet = bulletPool.EnableNextPoolObject();
                    bullet.transform.position = groundHit.point;
                    bullet.transform.localScale = new Vector3(.5f, .5f);
                }
            }
        }
    }
}
