using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using UnityEngine;
namespace MetroidDX.Enemy.IA
{
    public class GadoraIA : EnemyBase
    {
        [SerializeField] GameObject gadoraBlast;
        [SerializeField] Transform shootPoint;
        [SerializeField] Collider2D hurtbox;
        private int id => transform.position.GetHashCode();
        private BoxCollider2D doorCollider => transform.parent.gameObject.GetComponent<BoxCollider2D>();
        private int[] attackPattern = new int[10];
        new void Awake()
        {
            base.Awake();
            enemyHealth = GetComponentInChildren<EnemyHealth>();
            for (int i = 0; i < attackPattern.Length; i++)
                attackPattern[i] = Random.Range(2, 3);
        }
        private new void OnEnable()
        {
            if (GameSessionData.instance.GadoraExist(id))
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
                GameSessionData.instance.AddGadora(id);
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
            bool facingRight = transform.parent.parent.localScale.x == 1;
            GameObject blast = Instantiate(gadoraBlast, shootPoint.position, Quaternion.identity);
            blast.transform.localRotation = new Quaternion(0, 0, facingRight ? 0 : 90, 0);
            Weapon blastBullet = blast.GetComponent<Weapon>();
            blastBullet.Direction = facingRight ? Vector2.right : Vector2.left;
        }
    }
}
