
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class Waver : ViolaAI
    {
        [SerializeField] float amplitude = 2;
        [SerializeField] float frequency = 1;
        protected new void Awake()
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

            Vector2 velocity = new Vector2(CurrentSpeed * direction.x, newY);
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
