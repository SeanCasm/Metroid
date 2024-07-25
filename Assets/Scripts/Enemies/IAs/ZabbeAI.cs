using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class ZabbeAI : ZebboAI, ISpawnable
    {
        [SerializeField] protected float amplitude = 2;
        [SerializeField] protected float frequency = 1;
        protected new void FixedUpdate()
        {
            if (targetReached)
            {
                float newY = Mathf.Sin(Time.time * frequency) * amplitude;

                Vector2 velocity = new(CurrentSpeed * direction.x, newY);
                base.SetVelocity(velocity);
            }
            else
            {
                base.SetVelocity(CurrentSpeed * direction);
            }
        }
    }
}