using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemy
{
    public class LookPlayerFirst : Weapon
    {
        [Tooltip("Represents the limit (negative and positive) of the angle when this object looks right toward the player")]
        [SerializeField, Range(-1f, 45f)] protected float angleLimit;

        new void OnEnable()
        {
            base.OnEnable();
            base.SetDirectionAndRotationLimit(angleLimit);
        }
        new void OnTriggerEnter2D(Collider2D other)
        {
            base.OnTriggerEnter2D(other);
        }
    }
}

