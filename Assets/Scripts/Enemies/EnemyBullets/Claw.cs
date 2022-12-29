using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Enemy
{
    public class Claw : LookPlayerFirst, IDrop
    {
        private new void OnEnable()
        {
            base.OnEnable();
            base.SetDirectionAndRotation();
            StartCoroutine(nameof(Rotate));
        }
        new void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.GetComponent<IPlayerWeapon>() != null)
                base.DoDrop();

            if (collision.CompareTag("Player"))
                SetDamage(collision);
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
