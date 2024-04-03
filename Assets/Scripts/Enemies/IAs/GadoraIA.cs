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
        private int[] blinkPattern = new int[5];
        private Transform player;
        private bool isBlinking, isAttacking;
        new void Awake()
        {
            base.Awake();
            enemyHealth = GetComponentInChildren<EnemyHealth>();
            player = GameEssentials.current.playerController.transform;
            for (int i = 0; i < blinkPattern.Length; i++)
                blinkPattern[i] = Random.Range(0, 2);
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
        private void Update()
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);
            if (distanceToPlayer <= playerDistance && !isBlinking)
            {
                isBlinking = true;
            }
        }
        private void OnDisable()
        {
            enemyHealth.OnDamage -= OnDamage;
        }
        private void LateUpdate()
        {
            anim.SetBool("Blink", isBlinking);
            anim.SetBool("Attack", isAttacking);
        }
        private void OnDamage()
        {
            onDamage?.Invoke();
            if (enemyHealth.MyHealth <= 0)
            {
                doorCollider.enabled = true;
                RuntimeData.instance.AddEnemy(id);
            }

            isAttacking = isBlinking = true;
        }

        public void OpenEye()
        {
            if (isAttacking && isBlinking)
            {
                Attack();
                return;
            }
            int attack = Random.Range(0, 2);
            if (attack == 1)
                Attack();
            else
                Open();
        }
        void Animation_BlinkAgain()
        {
            int blink = Random.Range(0, 2);
            if (blink == 1)
            {
                Blink();
                return;
            }
        }
        void Open()
        {
            isAttacking = isBlinking = false;
        }
        void Blink()
        {
            isBlinking = true;
            isAttacking = false;
        }
        void Attack()
        {
            isBlinking = false;
            isAttacking = true;
        }
        void Animation_Attack()
        {
            GameObject blast = Instantiate(gadoraBlast, shootPoint.position, Quaternion.identity, null);
            blast.GetComponent<Weapon>().direction = transform.right;
            Blink();
        }
    }
}
