using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class AimToPlayer : Weapon
    {
        public Vector3 playerPosition { get; set; }
        protected void SetDirection() => Direction = (playerPosition - transform.position).normalized;
        protected new void OnEnable()
        {
            base.OnEnable();
            playerPosition = GameEssentials.current.playerController.TransformCenter;
            SetDirection();
            float rotationZ = Mathf.Atan2(Direction.y, Direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, rotationZ);
        }
        new void OnTriggerEnter2D(Collider2D other)
        {
            base.OnTriggerEnter2D(other);
        }
    }
}

