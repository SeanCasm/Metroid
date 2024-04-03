using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class LyIA : EnemyBase
    {
        [SerializeField] Vector2 direction;
        Vector2 lastVelocity;
        new void Awake()
        {
            base.Awake();
            currentSpeed = speed;
        }
        void FixedUpdate()
        {
            lastVelocity = rigid.velocity;
            base.SetVelocity(direction.normalized * currentSpeed);
        }
        void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.tag == "Suelo")
            {
                direction = Vector2.Reflect(lastVelocity.normalized, col.contacts[0].normal);
                base.SetVelocity(direction * Mathf.Max(currentSpeed, 0f));
            }
        }
    }
}
