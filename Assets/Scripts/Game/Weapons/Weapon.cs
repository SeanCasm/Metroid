using UnityEngine;
using MetroidDX.Game.Weapon;
using MetroidDX.Game.Scenario;
using MetroidDX.Game;

namespace MetroidDX.Player.Weapon
{
    public class Weapon : WeaponBase, IPlayerWeapon
    {
        [SerializeField] protected int tier;
        public int weaponTier => tier;
        protected bool collided;
        Collider2D collider;
        private void Start()
        {
            collider = GetComponent<Collider2D>();
        }
        protected void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag(Utilities.enemyTag))
            {
                CheckCollisions(collision);
                return;
            }
            collision.TryGetComponent(out Health health);
            bool hasShield = collision.TryGetComponent(out IShield shield);
            Vector2 front = transform.position + collider.bounds.extents * transform.right.x;
            Vector2 impactPoint = collision.ClosestPoint(front);
            if (hasShield)
            {
                rejected = shield.CheckRejection(this);
                if (!collided && rejected)
                {
                    RejectImpact(impactPoint);
                }
                else if (!collided)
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
                TryDoDamage(health);
                if (!collided) InstantiateImpactAndConfig(impactPoint);
                if (rejected) Reject();
                BackToGun();
            }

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

        public override void FloorCollision(Vector2 impactPoint)
        {
            if (!collided) InstantiateImpactAndConfig(impactPoint);
            BackToGun();
        }
        protected void InstantiateImpactAndConfig(Vector2 impactPoint)
        {
            var impact = Instantiate(properties.ImpactPrefab, impactPoint, Quaternion.identity, null);
            var config = impact.GetComponent<ImpactPrefabConfig>();
            config.Init(properties.ImpactConfig);
        }
        public WeaponData GetProperties()
        {
            return properties;
        }
    }
}
public enum WeaponType { Missile, SuperMissile, Beam, IceBeam, Plasma, Bomb, PoweBomb, Spazer, All }