using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.Enemy.Utils;
using MetroidDX.Game.Weapon;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemy
{
    public class Weapon : WeaponBase<int>, IPooleable
    {
        [SerializeField] protected float speed;
        [SerializeField] bool pooleable;
        [SerializeField] GameObject collisionParticles;
        [SerializeField] bool canDestroyBeams;
        public Transform parent { get; set; }
        protected new void OnEnable()
        {
            base.OnEnable();
            Invoke("BackToShootPoint", livingTime);
        }
        protected void Start()
        {
            rigid = GetComponent<Rigidbody2D>();
        }
        protected void OnBecameInvisible()
        {
            BackToShootPoint();
        }
        protected void BackToShootPoint()
        {
            CancelInvoke(nameof(BackToShootPoint));
            if (!pooleable)
            {
                Destroy(gameObject);
            }
            else
            {
                transform.position = parent.position;
                transform.SetParent(parent);
                gameObject.SetActive(false);
            }
        }

        protected void OnTriggerEnter2D(Collider2D collision)
        {
            Player.Weapon.Projectil p = collision.GetComponent<Player.Weapon.Projectil>();
            Vector2 impactPoint = Vector2.zero;
            if (canDestroyBeams && p != null)
            {
                impactPoint = collision.ClosestPoint(transform.position);
                p.FloorCollision(impactPoint);
                return;
            }
            switch (collision.tag)
            {
                case "Player":
                    Instantiate(collisionParticles, impactPoint, Quaternion.identity);
                    SetCollisionDamage(collision);
                    break;
                case "Suelo":
                    Instantiate(collisionParticles, impactPoint, Quaternion.identity);
                    BackToShootPoint();
                    break;

            }
        }
        protected void SetCollisionDamage(Collider2D collision)
        {
            PlayerKnockBack playerKnockBack = collision.GetComponent<PlayerKnockBack>();
            playerKnockBack.HitPlayer(damage, transform.position.x);
            Instantiate(collisionParticles, collision.ClosestPoint(transform.position), Quaternion.identity);
            BackToShootPoint();
        }
        protected void FixedUpdate()
        {
            rigid.MovePosition(transform.position + direction * Time.deltaTime * speed);
        }
        protected void DoDrop()
        {
            DropManager.instance.TryToDrop(transform.position);
            BackToShootPoint();
        }
    }
}