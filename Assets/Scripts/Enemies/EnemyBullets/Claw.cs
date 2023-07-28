using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Enemies
{
    public class Claw : AimToPlayer
    {
        private new void OnEnable()
        {
            base.OnEnable();
            StartCoroutine(nameof(Rotate));
        }
        new void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
                SetCollisionDamage(collision);
        }
        IEnumerator Rotate()
        {
            while (gameObject.activeSelf)
            {
                transform.Rotate(new Vector3(0, 0, 10), Space.Self);
                yield return new WaitForFixedUpdate();
            }
        }
    }
}
