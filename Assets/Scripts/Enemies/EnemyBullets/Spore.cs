using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class Spore : Weapon
    {
        [SerializeField] float horizontalTime = .25f;
        private float dir = 1;
        private float timer;
        private float initialX;
        private new void Start()
        {
            base.Start();
            initialX = transform.position.x;
            dir = Random.Range(0, 2) == 0 ? -1 : 1;
        }
        protected override void FixedUpdate()
        {
            rigid.velocity = new Vector2(dir * speed, speed * -Parent.up.y / 2) * Time.deltaTime;
            if ((transform.position.x >= initialX && dir == 1)
            || (transform.position.x <= initialX && dir == -1))
            {
                timer += Time.deltaTime;
                if (timer >= horizontalTime)
                {
                    dir *= -1;
                    timer = 0;
                }
            }
        }
    }
}