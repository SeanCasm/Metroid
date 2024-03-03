using MetroidDX.Data;
using UnityEngine;
namespace MetroidDX.Enemies.IA
{
    public class GadoraIA : EnemyBase
    {
        [SerializeField] GameObject gadoraBlast;
        [SerializeField] Transform shootPoint;
        [SerializeField] Collider2D hurtbox;
        private int id => transform.position.GetHashCode();
        private BoxCollider2D doorCollider => transform.parent.gameObject.GetComponent<BoxCollider2D>();
        private int[] attackPattern = new int[5];
        new void Awake()
        {
            base.Awake();
            enemyHealth = GetComponentInChildren<EnemyHealth>();
            for (int i = 0; i < attackPattern.Length; i++)
                attackPattern[i] = Random.Range(2, 3);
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

        private void OnDamage()
        {
            if (enemyHealth.MyHealth <= 0)
            {
                doorCollider.enabled = true;
                RuntimeData.instance.AddEnemy(id);
            }

            hurtbox.enabled = false;
            anim.SetBool("Blink", true);
            Invoke("OpenEye", attackPattern[Random.Range(0, attackPattern.Length)]);
        }

        public void OpenEye()
        {
            anim.SetBool("Blink", false);
            hurtbox.enabled = true;
        }
        public void Attack()
        {
            GameObject blast = Instantiate(gadoraBlast, shootPoint.position, Quaternion.identity);
            blast.transform.SetParent(null);
            blast.transform.eulerAngles = transform.parent.parent.eulerAngles;
            blast.GetComponent<Weapon>().direction = blast.transform.right;
        }
    }
}
