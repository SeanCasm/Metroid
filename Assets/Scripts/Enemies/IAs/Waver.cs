
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class Waver : ViolaAI
    {
        [SerializeField] protected float amplitude = 2;
        [SerializeField] protected float frequency = 1;
        protected override void Awake()
        {
            base.Awake();
            direction = transform.right;
        }
        protected override void Update()
        {
            base.Update();
        }
        protected new void FixedUpdate()
        {
            float newY = Mathf.Sin(Time.time * frequency) * amplitude;

            Vector2 velocity = new(CurrentSpeed * direction.x, newY);
            base.SetVelocity(velocity);
        }

        protected override void ChangeDirection(Vector2 normal)
        {
            base.Stop();
            Vector3 rotation = new(0, 180, 0);
            transform.Rotate(rotation);
            CurrentSpeed = speed;
            direction = transform.right;
        }
    }
}
