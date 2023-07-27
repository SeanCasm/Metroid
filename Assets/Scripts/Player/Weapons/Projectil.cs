using System.Collections;
using System.Collections.Generic;
using MetroidDX.Enemy;
using MetroidDX.Game.Health;
using MetroidDX.Game.Scenario;
using MetroidDX.Game.UI;
using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class Projectil : Weapon, IRejectable, IPooleable, IPlayerWeapon
    {
        [SerializeField] protected GameObject reject, impactClip;
        [SerializeField] protected float speed;
        [Tooltip("When beam collides generates this impact.")]
        [SerializeField] protected GameObject impactPrefab;
        [SerializeField] bool pooleable;
        public System.Action onCollision;
        protected IDamageable<float> health;
        private bool poolRemoved;
        protected bool collided;
        protected IInvulnerable iInvulnerable;
        public Transform parent { get; set; }

        #region Unity methods
        protected void Awake()
        {
            rigid = GetComponent<Rigidbody2D>();
        }
        protected void OnDisable()
        {
            Pool.OnPoolChanged -= PoolChanged;
            poolRemoved = false;
        }
        protected new void OnEnable()
        {
            base.OnEnable();
            collided = false;
            Invoke("BackToGun", livingTime);
            if (hotPoints > 0)
                OverHeatBar.onFire?.Invoke(hotPoints);
            if (parent != null)
            {
                direction = parent.right;
                transform.eulerAngles = parent.eulerAngles;
            }
            transform.SetParent(null);
            Pool.OnPoolChanged += PoolChanged;
        }
        protected void FixedUpdate()
        {
            if (!rejected) rigid.velocity = direction.normalized * speed * Time.deltaTime;
        }
        protected void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Enemy"))
            {
                BodyShield bs;
                health = collision.GetComponent<IDamageable<float>>();
                iInvulnerable = collision.GetComponent<IInvulnerable>();
                bool hasShield = collision.TryGetComponent<BodyShield>(out bs);
                Vector2 impactPoint = collision.ClosestPoint(transform.position);
                if (hasShield)
                {
                    base.TryAvoidBodyShield(beamType, bs);
                    if (!collided && rejected)
                    {
                        Instantiate(impactPrefab, impactPoint, Quaternion.identity, null);
                        Reject();
                        BackToGun();
                    }
                }
                else if (health == null && iInvulnerable != null)
                {
                    Instantiate(impactPrefab, impactPoint, Quaternion.identity, null);
                    Reject();
                    BackToGun();
                }
                else if (health != null && iInvulnerable != null)
                {
                    TryDoDamage(damage, health, beamType, iInvulnerable);
                    if (!collided) Instantiate(impactPrefab, impactPoint, Quaternion.identity, null);
                    if (rejected) Reject();
                    BackToGun();
                }
                return;
            }
            else CheckCollisions(collision);
        }
        protected void CheckCollisions(Collider2D collision)
        {
            Vector2 impactPoint = collision.ClosestPoint(transform.position);
            if (collision.CompareTag("EnemyBeam"))
            {
                IDrop iDrop = collision.GetComponent<IDrop>();
                if (iDrop != null) FloorCollision(impactPoint);
            }
            else if (collision.CompareTag("Suelo") && collision.name != "freezed") FloorCollision(impactPoint);
            else if (collision.CompareTag("Crumble"))
            {
                collision.GetComponent<CrumbleBlock>().CheckCollision(gameObject.tag, FloorCollision, impactPoint);
            }
        }
        private void PoolChanged() => poolRemoved = true;
        protected virtual void BackToGun()
        {
            if (poolRemoved || !pooleable) Destroy(gameObject);
            else
            {
                onCollision?.Invoke();
                transform.SetParent(parent);
                transform.position = parent.position;
                gameObject.SetActive(false);

            }
            collided = true;
            rejected = false;
        }
        public void FloorCollision(Vector2 impactPoint)
        {
            if (impactClip) Instantiate(impactClip);
            if (!collided) Instantiate(impactPrefab, impactPoint, Quaternion.identity, null);
            BackToGun();
        }
        protected void OnBecameInvisible()
        {
            if (!collided) BackToGun();
        }
        #endregion
        public void Reject()
        {
            Instantiate(reject);
            BackToGun();
        }
    }
}
