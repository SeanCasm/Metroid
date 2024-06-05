using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.Weapon;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class GroundFire : WeaponBase
    {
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
            yield return new WaitForSeconds(Lifetime);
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
            if (other.CompareTag(Utilities.playerTag))
            {
                PlayerKnockBack playerKnockBack = other.GetComponent<PlayerKnockBack>();
                playerKnockBack.TryHitPlayer(Damage, transform.position.x);
            }
        }
    }
}
