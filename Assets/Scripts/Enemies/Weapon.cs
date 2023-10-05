using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game;
using MetroidDX.Game.Weapon;
using MetroidDX.Player;
using UnityEngine;
using UnityEngine.Events;

namespace MetroidDX.Enemies
{
    public class Weapon : WeaponBase<int>, IPooleable
    {
        [SerializeField] protected float speed;
        [SerializeField] bool pooleable;
        [SerializeField] bool canDestroyBeams;
        [SerializeField] GameObject collisionParticles;
        [SerializeField] UnityEvent<Collider2D> onPlayerCollision;
        [Header("Drop settings")]
        [SerializeField] bool dropeable;
        [SerializeField] DropProbs dropProbs;
        public Transform parent { get; set; }
        protected void OnEnable()
        {
            if (startSound != null) Instantiate(startSound);
            Invoke("BackToShootPoint", lifeTime);
        }
        protected void OnBecameInvisible()
        {
            BackToShootPoint();
        }
        protected void BackToShootPoint()
        {
            // CancelInvoke(nameof(BackToShootPoint));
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
            bool isPlayerWeapon = collision.TryGetComponent(out Player.Weapon.Projectil weapon);
            Vector2 impactPoint = collision.ClosestPoint(transform.position);
            if (canDestroyBeams && isPlayerWeapon)
            {
                InstantiateParticles();
                weapon.FloorCollision(impactPoint);
                BackToShootPoint();
                return;
            }

            if (isPlayerWeapon && dropeable)
            {
                DropManager.instance.TryToDrop(transform.position, dropProbs);
                InstantiateParticles();
                weapon.FloorCollision(impactPoint);
                BackToShootPoint();
                return;
            }
            switch (collision.tag)
            {
                case "Player":
                    onPlayerCollision?.Invoke(collision);
                    InstantiateParticles();
                    SetCollisionDamage(collision);
                    break;
                case "Suelo":
                    InstantiateParticles();
                    BackToShootPoint();
                    break;

            }
            void InstantiateParticles()
            {
                if (collisionParticles)
                    Instantiate(collisionParticles, impactPoint, Quaternion.identity);

            }
        }
        protected void SetCollisionDamage(Collider2D collision)
        {
            PlayerKnockBack playerKnockBack = collision.GetComponent<PlayerKnockBack>();
            playerKnockBack.TryHitPlayer(damage, transform.position.x);
            if (collisionParticles)
                Instantiate(collisionParticles, collision.ClosestPoint(transform.position), Quaternion.identity);
            BackToShootPoint();
        }
        protected virtual void FixedUpdate()
        {
            rigid.velocity = direction * speed;
        }
    }
}