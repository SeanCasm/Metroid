using System.Collections;
using UnityEngine;
namespace MetroidDX.Enemies
{
    [RequireComponent(typeof(Pool))]
    public class PKSUnit01AI : PKSUnitAI
    {
        private Pool pool;
        private new void Awake()
        {
            base.Awake();
            pool = GetComponent<Pool>();
        }
        private new void OnEnable()
        {
            base.OnEnable();
            pDetect.OnOut += BackToPatrol;
        }
        private new void OnDisable()
        {
            base.OnDisable();
            pDetect.OnOut -= BackToPatrol;
        }
        protected override void Animation_Attack()
        {
            StartCoroutine(nameof(Burst));
        }
        private IEnumerator Burst()
        {
            int i = 3;
            base.PlayAttackClip();
            while (i > 0)
            {
                pool.ActiveNextPoolObject();
                yield return new WaitForSeconds(.2f);
                i--;
            }
        }
    }
}
