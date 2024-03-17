using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class ExplosionImpulse : MonoBehaviour
    {
        private bool impulsing;
        private void OnEnable()
        {
            impulsing = false;
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player") && !impulsing)
            {
                if (Vector2.Distance(other.transform.position, transform.position) < .2f)
                {
                    JumpController jc = other.GetComponentInParent<JumpController>();
                    Vector3 target = ExplosionQuadrant(other);
                    jc.JumpByBomb(target);
                    impulsing = true;
                }
            }
        }
        Vector3 ExplosionQuadrant(Collider2D other)
        {
            Vector3 playerPosition = other.transform.position;
            Vector3 bombPosition = transform.position;
            Vector3 direction = (playerPosition - bombPosition).normalized;
            Vector3 target = bombPosition + direction * .64f;

            return target;
        }

    }
}
