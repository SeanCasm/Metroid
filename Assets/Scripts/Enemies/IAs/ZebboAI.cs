using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    /// <summary>
    /// Enemy instantiated in the pool of enemies.
    /// </summary>
    public class ZebboAI : EnemyBase, ISpawnable
    {
        public Vector2 PlayerPosition { get; set; }
        protected bool targetReached = false;
        protected Vector2 direction;
        protected void OnDisable()
        {
            targetReached = false;
        }
        protected void Update()
        {
            if (!targetReached)
            {
                float distanceToTarget = Mathf.Abs(Mathf.Abs(transform.position.y) - Mathf.Abs(PlayerPosition.y));
                if (distanceToTarget < .05f)
                {
                    direction = (PlayerPosition - (Vector2)transform.position).normalized;
                    direction.y = 0;
                    targetReached = true;
                }
            }
        }
        protected void FixedUpdate()
        {
            base.SetVelocity(CurrentSpeed * direction);
        }
        protected new void OnBecameInvisible()
        {
            gameObject.SetActive(false);
        }
        public void Enable(Vector2 playerPosition, Vector2 spawn)
        {
            gameObject.SetActive(true);
            transform.SetParent(null);
            transform.position = spawn;
            PlayerPosition = playerPosition;
            direction = Vector2.up;
        }
    }
}
