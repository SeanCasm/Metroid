using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Player;
namespace MetroidDX.Enemies
{
    public class BlackHole : AimToPlayer
    {
        [SerializeField] CircleCollider2D circleCollider;
        private Animator anim;
        private Vector3 playerPos;
        private bool collided;
        protected new void OnEnable()
        {
            playerPos = GameEssentials.current.playerController.TransformCenter;
            Invoke("Anim", 5f);
        }
        void Awake()
        {
            anim = GetComponent<Animator>();
            transform.SetParent(null);
        }
        private void Update()
        {
            if (!collided)
                Direction = (playerPos - transform.position).normalized;
            else Speed = 0;
        }

        private new void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Suelo") && collision.IsTouching(circleCollider))
            {
                Anim();
            }
            else if (collision.GetComponent<Player.Weapon.Projectil>() != null)
            {
                Vector2 impactPoint = collision.ClosestPoint(transform.position);
                var b = collision.GetComponent<Player.Weapon.Projectil>();
                b.FloorCollision(impactPoint);
            }
            else if (collision.CompareTag("Player"))
            {
                PlayerKnockBack playerKnockBack = collision.GetComponent<PlayerKnockBack>();
                playerKnockBack.TryHitPlayer(Damage, transform.position.x);

                Anim();
            }
        }
        public void Destroy()
        {
            Destroy(gameObject);
        }
        void Anim()
        {
            collided = true;
            anim.SetBool("OnGround", true);
        }
    }
}
