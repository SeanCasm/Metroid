using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class SovaAI : WallWalking
    {
        [SerializeField] float fireRate = 1.1f;
        private Pool bulletPool;
        private void Start()
        {
            bulletPool = GetComponent<Pool>();
            StartCoroutine(nameof(FireTail));
        }
        private new void Update()
        {
            base.Update();
            if (pDetect.IsDetected)
            {
                if (pDetect.GetPlayerTransformCenter().x < transform.position.x
                && transform.eulerAngles.y != 180)
                {
                    transform.eulerAngles = new Vector3(0, 180, 0);
                }
                else if (pDetect.GetPlayerTransformCenter().x > transform.position.x
                    && transform.eulerAngles.y != 0)
                {
                    transform.eulerAngles = new Vector3(0, 0, 0);
                }
            }
        }
        private IEnumerator FireTail()
        {
            yield return new WaitUntil(() => bulletPool.anyBulletIntoPool);
            while (true)
            {
                yield return new WaitForSeconds(fireRate);
                RaycastHit2D groundHit = Physics2D.Raycast(transform.position, -transform.up, floorAware, groundLayer);
                if (groundHit)
                {
                    GameObject bullet = bulletPool.EnableNextPoolObject();
                    bullet.transform.position = groundHit.point;
                    bullet.transform.localScale = new Vector3(.5f, .5f);
                }
            }
        }
    }
}
