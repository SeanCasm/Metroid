using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.Weapon;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class GroundFire : WeaponBase<int>, IPooleable
    {
        [SerializeField] bool pooleable;
        public Transform parent { get; set; }
        private new void OnEnable()
        {
            StartCoroutine(nameof(Vanish));
        }
        private void BackToShootPoint()
        {
            transform.position = parent.position;
            transform.SetParent(parent);
            gameObject.SetActive(false);
            transform.localScale = Vector2.one;
        }
        private IEnumerator Vanish()
        {
            yield return new WaitForSeconds(lifeTime);
            float count = transform.localScale.x;
            while (count > 0)
            {
                transform.localScale = new Vector3(count, count);
                count -= Time.deltaTime;
            }
            if (pooleable)
                BackToShootPoint();
            else
                Destroy(gameObject);
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                PlayerKnockBack playerKnockBack = other.GetComponent<PlayerKnockBack>();
                playerKnockBack.TryHitPlayer(damage, transform.position.x);
            }
        }
    }
}
