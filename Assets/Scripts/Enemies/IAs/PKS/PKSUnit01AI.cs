using System.Collections;
using UnityEngine;
namespace MetroidDX.Enemies.AI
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
        }
        private new void OnDisable()
        {
            base.OnDisable();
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
                pool.EnableNextPoolObject();
                yield return new WaitForSeconds(.2f);
                i--;
            }
            base.Animation_Attack();
        }
    }
}
