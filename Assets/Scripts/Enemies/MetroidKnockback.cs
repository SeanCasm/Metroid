using System.Collections;
using MetroidDX.Enemies.AI;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class MetroidKnockback : MonoBehaviour
    {
        [SerializeField] float knockbackForce = 2.5f;
        private Rigidbody2D rigid;
        private MetroidIA metroidIA;
        private void Start()
        {
            rigid = GetComponentInParent<Rigidbody2D>();
            metroidIA = GetComponentInParent<MetroidIA>();
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            bool canReject = other.TryGetComponent(out IEnemyStunner stunner);
            if (canReject && metroidIA.canCheck)
            {
                float dir = Mathf.Sign(transform.position.x - other.transform.position.x);
                int knockBackTime = stunner.Stun();
                metroidIA.canCheck = false;
                StartCoroutine(Knockback(dir, knockBackTime));
            }

        }
        private IEnumerator Knockback(float dir, float time)
        {
            float counter = 0;
            while (counter <= time)
            {
                rigid.velocity = new Vector2(knockbackForce * dir, knockbackForce) * Time.deltaTime;
                yield return new WaitForEndOfFrame();
                counter += Time.deltaTime;
            }
            metroidIA.canCheck = true;
        }
    }
}
