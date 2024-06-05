using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class ShooterLook : Weapon
    {
        new void Awake()
        {
            base.Awake();
        }
        new void OnEnable()
        {
            base.OnEnable();
            Direction = transform.right;
        }
        new void FixedUpdate()
        {
            base.FixedUpdate();
        }
        new void OnTriggerEnter2D(Collider2D other)
        {
            base.OnTriggerEnter2D(other);
        }
    }

}
