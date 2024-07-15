using UnityEngine;
namespace MetroidDX.Enemies
{
    public class Fireball : Weapon
    {
        [SerializeField] private GameObject groundFireBall;

        new void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag(Utilities.groundTag))
            {
                Vector2 pos = base.GetImpactPoint();
                GameObject gF = Instantiate(groundFireBall, pos, Quaternion.identity, null);
                gF.transform.localScale = transform.localScale;
            }
            base.OnTriggerEnter2D(collision);
        }
        protected new void OnBecameInvisible()
        {
        }
    }
}
