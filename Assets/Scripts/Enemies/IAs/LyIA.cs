using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class LyIA : EnemyBase<PlayerDetector>
    {
        [SerializeField] Vector2 direction;
        Vector2 lastVelocity;
        new void Awake()
        {
            base.Awake();
            CurrentSpeed = speed;
        }
        void FixedUpdate()
        {
            lastVelocity = Rigid.velocity;
            base.SetVelocity(direction.normalized * CurrentSpeed);
        }
        void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.tag == "Suelo")
            {
                direction = Vector2.Reflect(lastVelocity.normalized, col.contacts[0].normal);
                base.SetVelocity(direction * Mathf.Max(CurrentSpeed, 0f));
            }
        }
    }
}
