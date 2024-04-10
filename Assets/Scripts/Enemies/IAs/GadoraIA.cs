using MetroidDX.Data;
using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Enemies.AI
{
    public class GadoraIA : EnemyBase
    {
        [SerializeField] GameObject gadoraBlast;
        [SerializeField] Transform shootPoint;
        [SerializeField] UnityEvent onDamage;
        [SerializeField] float playerDistance = .16f * 5;
        private int id => transform.position.GetHashCode();
        private BoxCollider2D doorCollider => transform.parent.gameObject.GetComponent<BoxCollider2D>();
        private bool isAttacking;
        new void Awake()
        {
            base.Awake();
            enemyHealth = GetComponentInChildren<EnemyHealth>();
        }
        private new void OnEnable()
        {
            if (RuntimeData.instance.HasEnemy(id))
            {
                doorCollider.enabled = true;
                Destroy(gameObject);
                return;
            }

            base.OnEnable();
            doorCollider.enabled = false;
            enemyHealth.OnDamage += OnDamage;
        }
        private void OnDisable()
        {
            enemyHealth.OnDamage -= OnDamage;
        }
        private void LateUpdate()
        {
            Anim.SetBool("Attack", isAttacking);
        }
        private void OnDamage()
        {
            onDamage?.Invoke();
            if (enemyHealth.MyHealth <= 0)
            {
                doorCollider.enabled = true;
                RuntimeData.instance.AddEnemy(id);
            }

            isAttacking = true;
        }
        void Animation_Attack()
        {
            GameObject blast = Instantiate(gadoraBlast, shootPoint.position, transform.rotation, transform);
            blast.transform.SetParent(null, true);
            isAttacking = false;
            // blast.GetComponent<Weapon>().direction = transform.right;
        }
    }
}
