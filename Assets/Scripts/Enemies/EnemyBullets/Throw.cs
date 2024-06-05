using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class Throw : Weapon
    {
        [SerializeField] float timeTillHit = .65f;
        [SerializeField] float maxTravelDistance = 1.2f, maxAltitude = 1f;
        new void OnEnable()
        {
            base.OnEnable();
            Invoke(nameof(BackToGun), Lifetime);
        }
        new void OnBecameInvisible()
        {
            base.OnBecameInvisible();
        }
        void Update()
        {

        }
        protected override void FixedUpdate()
        {
        }
        public void ThrowPrefab(Transform throwPoint, Vector3 target)
        {
            float xDistance = target.x - throwPoint.position.x;
            xDistance = Mathf.Clamp(Mathf.Abs(xDistance), 0.02f, maxTravelDistance) * Mathf.Sign(xDistance);

            float yDistance = target.y - throwPoint.position.y;
            yDistance = Mathf.Clamp(yDistance, 0.02f, maxAltitude);

            float gravity = Mathf.Abs(Physics2D.gravity.y);
            float throwAngle = Mathf.Atan((yDistance + (0.5f * gravity * Mathf.Pow(timeTillHit, 2))) / xDistance);

            float totalVelocity = xDistance / (Mathf.Cos(throwAngle) * timeTillHit);

            float xVelocity = totalVelocity * Mathf.Cos(throwAngle);
            float yVelocity = totalVelocity * Mathf.Sin(throwAngle);

            rigid = GetComponent<Rigidbody2D>();

            rigid.velocity = new Vector2(xVelocity, yVelocity);
        }
    }
}
