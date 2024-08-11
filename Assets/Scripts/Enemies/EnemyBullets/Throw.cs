using UnityEngine;
namespace MetroidDX.Enemies
{
    public class Throw : Weapon
    {
        [SerializeField] float timeTillHit = .65f;
        [SerializeField] float maxTravelDistance = 1.2f, maxAltitude = 1f;
        bool gravityEnabled;
        private new void OnEnable()
        {
            base.OnEnable();
            Invoke(nameof(EnableGravity), .32f);
        }
        private void OnDisable()
        {
            gravityEnabled = false;
            CancelInvoke(nameof(EnableGravity));
        }
        private new void FixedUpdate()
        {
            if (gravityEnabled)
            {
                if (Direction.y > -1)
                    Direction += Vector2.down * .15f;
                base.FixedUpdate();
            }
            else
            {
                base.FixedUpdate();
            }
        }
        void EnableGravity()
        {
            gravityEnabled = true;
        }
    }
}
