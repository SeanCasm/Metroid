using MetroidDX.Game;
using MetroidDX.Game.Scenario;
using MetroidDX.Game.UI;
using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class Projectil : Weapon, IRejectable, IPlayerWeapon
    {
        [SerializeField] protected GameObject reject;
        [SerializeField] protected float speed;
        [Tooltip("When beam collides generates this impact.")]
        [SerializeField] protected GameObject impactPrefab;
        [SerializeField] ImpactConfig impactConfig;
        public System.Action onCollision;
        private bool poolRemoved;
        protected bool collided;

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
            Invoke(nameof(BackToGun), lifeTime);
            if (hotPoints > 0)
                OverHeatBar.onFire?.Invoke(hotPoints);
            if (parent != null)
            {
                Direction = parent.right;
                transform.eulerAngles = parent.eulerAngles;
            }
            transform.SetParent(null);
            Pool.OnPoolChanged += PoolChanged;
        }
        protected void FixedUpdate()
        {
            if (!rejected) rigid.velocity = Direction.normalized * speed;
        }
        protected void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag(Utilities.enemyTag))
            {
                collision.TryGetComponent(out Health<float> health);
                bool hasShield = collision.TryGetComponent(out IShield shield);
                Vector2 impactPoint = collision.ClosestPoint(transform.position);
                if (hasShield)
                {
                    rejected = shield.CheckRejection(this);
                    if (!collided && rejected)
                    {
                        RejectImpact(impactPoint);
                    }
                    else if (!collided && !reject)
                    {
                        InstantiateImpactAndConfig(impactPoint);
                        BackToGun();
                    }
                }
                else if (health == null)
                {
                    RejectImpact(impactPoint);
                }
                else if (health != null)
                {
                    TryDoDamage(damage, health, beamType);
                    if (!collided) InstantiateImpactAndConfig(impactPoint);
                    if (rejected) Reject();
                    BackToGun();
                }
                return;
            }
            else CheckCollisions(collision);

            void RejectImpact(Vector2 impactPoint)
            {
                InstantiateImpactAndConfig(impactPoint);
                Reject();
                BackToGun();
            }
        }

        protected void CheckCollisions(Collider2D collision)
        {
            Vector2 impactPoint = collision.ClosestPoint(transform.position);
            if (collision.CompareTag(Utilities.groundTag) && collision.name != "freezed") FloorCollision(impactPoint);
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
            if (!collided) InstantiateImpactAndConfig(impactPoint);
            BackToGun();
        }
        protected void InstantiateImpactAndConfig(Vector2 impactPoint)
        {
            var impact = Instantiate(impactPrefab, impactPoint, Quaternion.identity, null);
            var config = impact.GetComponent<ImpactPrefabConfig>();
            if (impactConfig)
                config.Init(impactConfig);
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
