using System.Collections;
using System.Collections.Generic;
using MetroidDX.Enemies.IA;
using MetroidDX.Player.Weapon;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class MetroidKnockback : MonoBehaviour
    {
        [SerializeField] float knockbackTime = .5f;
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
            Bomb bomb;
            bool isBomb = other.TryGetComponent<Bomb>(out bomb);
            if (isBomb)
            {
                metroidIA.canCheck = false;
                float dir = Mathf.Sign(transform.position.x - other.transform.position.x);
                StartCoroutine(nameof(Knockback), dir);
            }

        }
        private IEnumerator Knockback(float dir)
        {
            float counter = knockbackTime;
            while (counter > 0)
            {
                rigid.velocity = new Vector2(knockbackForce * dir, knockbackForce) * Time.deltaTime;
                yield return new WaitForEndOfFrame();
                counter -= Time.deltaTime;
            }
            metroidIA.canCheck = true;
        }
    }
}
