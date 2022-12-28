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
            {
                base.DoDrop();
            }
            base.OnTriggerEnter2D(collision);
        }
        IEnumerator Rotate()
        {
            while (true)
            {
                transform.Rotate(new Vector3(0, 0, 10), Space.Self);
                yield return null;
            }
        }
    }
}
