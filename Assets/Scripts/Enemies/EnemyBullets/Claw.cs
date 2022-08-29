using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Enemy
{
    public class Claw : LookPlayerFirst, IDrop
    {
        new void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.GetComponent<IPlayerWeapon>() != null)
            {
                base.DoDrop();
            }
            base.OnTriggerEnter2D(collision);
        }
    }
}
