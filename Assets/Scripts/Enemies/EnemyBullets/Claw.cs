using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Enemies
{
    public class Claw : AimToPlayer
    {
        [SerializeField] float groundDistance = .16f;
        [SerializeField] LayerMask groundLayer;
        private new void OnEnable()
        {
            base.OnEnable();
            StartCoroutine(nameof(Rotate));
        }
        private void Update()
        {
            RaycastHit2D r = Physics2D.BoxCast(transform.position,
                Vector2.one * groundDistance,
                0,
                transform.right,
                0,
                groundLayer
            );
            if (r.collider != null && speed != 0)
                ChangeDirection(r.normal);
        }
        new void OnTriggerEnter2D(Collider2D collision)
        {
            base.OnTriggerEnter2D(collision);
        }
        private void ChangeDirection(Vector2 normal)
        {
            float currentSpeed = speed;
            speed = 0;
            direction = Vector2.Reflect(direction, normal);
            speed = currentSpeed;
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
