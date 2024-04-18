using MetroidDX.Game.UI;
using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class BeamCharged : Projectil
    {
        new void OnEnable()
        {
            Invoke("BackToGun", lifeTime);
            OverHeatBar.onFire.Invoke(hotPoints);
            Direction = transform.parent.right;
            transform.eulerAngles = transform.parent.eulerAngles;
        }
        new private void Awake()
        {
            base.Awake();
        }
        new void FixedUpdate()
        {
            if (!rejected) rigid.velocity = Direction.normalized * speed;
        }
        new void OnTriggerEnter2D(Collider2D collision)
        {
            base.OnTriggerEnter2D(collision);
        }
    }
}
