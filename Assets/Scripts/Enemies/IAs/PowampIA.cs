using UnityEngine;
namespace MetroidDX.Enemies.AI
{

    public class PowampIA : EnemyBase<PlayerDetector>
    {
        [SerializeField] private float groundDistance, swimVelocity;
        [SerializeField] Pool pool;
        private bool facingUp, ignoring;
        int groundLayerIndex;
        void Start()
        {
            groundLayerIndex = Utilities.GetGroundLayerIndex();
            facingUp = true;
        }
        Vector2 direction;
        private void Update()
        {
            if (facingUp)
                direction = Vector2.up;
            else
                direction = Vector2.down;

            if (Physics2D.Raycast(transform.position, direction, groundDistance, groundLayerIndex))
                facingUp = !facingUp;
        }
        private void FixedUpdate()
        {
            if (facingUp)
                base.SetVelocity(new Vector2(0f, swimVelocity));
            else
                base.SetVelocity(new Vector2(0f, swimVelocity * -1f));
        }
        void StopIgnore()
        {
            ignoring = false;
        }
        private void LateUpdate()
        {
            Anim.SetBool("detected", pDetect.IsDetected && !ignoring);
        }
        public void Shoot()
        {
            int degrees = 45;
            Vector2[] directions = new Vector2[8];
            for (int i = 0; i < 8; i++)
            {
                directions[i] = Quaternion.Euler(0, 0, degrees) * Vector2.right;
                degrees += 45;
            }
            pool.EnableNextPoolObjects(8, directions);

            ignoring = true;
            Invoke(nameof(StopIgnore), 2.5f);
        }
    }
}
