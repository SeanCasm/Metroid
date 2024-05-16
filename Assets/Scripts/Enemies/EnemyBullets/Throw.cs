using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class Throw : Weapon
    {
        [SerializeField] float timeTillHit, maxTravelDistance = 1.2f, maxAltitude = 1f;
        new void Start()
        {
            base.Start();
        }
        void Awake()
        {
            base.OnEnable();
        }
        new void OnEnable()
        {
            Invoke("BackToShootPoint", lifeTime);
        }
        new void OnBecameInvisible()
        {
            base.OnBecameInvisible();
        }
        new void FixedUpdate()
        {

        }
        // <summary>
        /// Makes a parabolic trajectory through the bullet throw point and target
        /// </summary>
        /// <param name="throwPoint">transform of throw point</param>
        /// <param name="target">transform of the target point</param>
        public void ThrowPrefab(Transform throwPoint, Vector3 target)
        {
            if (rigid == null)
                rigid = GetComponent<Rigidbody2D>();
            Vector3 velocity = Utilities.ParabolicThrow(throwPoint, target, maxTravelDistance, maxAltitude, timeTillHit);
            rigid.velocity = velocity;
        }
    }
}
