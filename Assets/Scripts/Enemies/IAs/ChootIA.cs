using System.Collections;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class ChootIA : EnemyBase<PlayerDetector>
    {
        #region Properties
        [SerializeField] GameObject bulletPrefab;
        private Transform shootpoint;
        bool isAttacking, isCooldownActivated;
        #endregion
        #region Unity Methods
        new void Awake()
        {
            base.Awake();
            shootpoint = transform.Find("Shootpoint");
        }
        private new void OnEnable()
        {
            pDetect.OnDetection += StartJump;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= StartJump;
        }
        void LateUpdate()
        {
            Anim.SetBool("Jump", isAttacking && !isCooldownActivated);
        }
        void StartJump()
        {
            isAttacking = true;
        }
        void Animation_StartAttack()
        {
            StartCoroutine(Attack());
        }
        void Animation_StopAttack()
        {
            isCooldownActivated = true;
            isAttacking = false;
            Invoke(nameof(StartCheck), 2);
            StopCoroutine(Attack());
        }
        void StartCheck()
        {
            isCooldownActivated = false;
            if (pDetect.IsDetected)
                StartJump();
        }
        #endregion
        IEnumerator Attack()
        {
            while (isAttacking)
            {
                GameObject bullet = Instantiate(bulletPrefab, shootpoint.position, transform.rotation);
                bullet.GetComponent<Weapon>().Direction = -transform.up;
                yield return new WaitForSeconds(.3f);
                yield return new WaitWhile(() => myHealth.IsFreezed);
            }
        }
    }
}
