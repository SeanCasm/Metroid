using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class Fireball : AimToPlayer
    {
        [SerializeField] private GameObject groundFireBall;
        [SerializeField] float groundFireBallTime;

        new void OnTriggerEnter2D(Collider2D collision)
        {
            base.OnTriggerEnter2D(collision);
            if (collision.CompareTag("Suelo"))
            {
                Vector2 pos = collision.ClosestPoint(transform.position);
                GameObject gF = Instantiate(groundFireBall, pos, Quaternion.identity, null);
                gF.transform.localScale = transform.localScale;
                Destroy(gF, groundFireBallTime);
                transform.SetParent(gF.transform);
                gameObject.SetActive(false);
            }
        }

    }
}
