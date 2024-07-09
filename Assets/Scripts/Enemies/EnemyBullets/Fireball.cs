using UnityEngine;
namespace MetroidDX.Enemies
{
    public class Fireball : Weapon
    {
        [SerializeField] private GameObject groundFireBall;

        new void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.collider.CompareTag(Utilities.groundTag))
            {
                Vector2 pos = collision.GetContact(0).point;
                GameObject gF = Instantiate(groundFireBall, pos, Quaternion.identity, null);
                gF.transform.localScale = transform.localScale;
            }
            base.OnCollisionEnter2D(collision);
        }
        protected new void OnBecameInvisible()
        {
        }
    }
}
