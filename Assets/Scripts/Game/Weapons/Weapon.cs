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
        protected Collider2D collider;
        public WeaponType BeamType => beamType;
        protected void Start()
        {
            collider = GetComponent<Collider2D>();
        }
        protected override void OnEnable()
        {
            base.OnEnable();
            collided = false;
            Invoke(nameof(BackToGun), Lifetime);
            ConfigParent();
            Direction = transform.right;
        }

        protected override void BackToGun()
        {
            if (!collided && IsVisible)
                CreateImpact(transform.position);
            collided = true;
            base.BackToGun();
        }
        protected virtual void OnTriggerEnter2D(Collider2D collision)
        {
            bool isEnemy = collision.CompareTag(Utilities.enemyTag);
            if (isEnemy)
                TryDamageEnemy(collision);
            else
                CheckForCollisions(collision);
        }

        protected void TryDamageEnemy(Collider2D collision)
        {
            bool hasHealth = collision.TryGetComponent(out Health health);
            bool hasShield = collision.TryGetComponent(out IShield shield);
            Vector2 impactPoint = GetImpactPoint("Hurt");
            if (hasShield)
            {
                rejected = shield.CheckRejection(this);
                if (!collided)
                    CreateImpact(impactPoint);

                if (rejected)
                    Reject();

                BackToGun();
                return;
            }
            if (hasHealth)
            {
                TryDoDamage(health, beamType);
                if (!collided)
                    CreateImpact(impactPoint);
                if (rejected)
                    Reject();

                BackToGun();
            }
        }
        protected void CheckForCollisions(Collider2D collision)
        {
            Vector2 impactPoint = GetImpactPoint();
            if (collision.CompareTag(Utilities.groundTag) && collision.name != "freezed")
                FloorCollision(impactPoint);
            else if (collision.CompareTag("Crumble"))
                collision.GetComponent<CrumbleBlock>().Break(beamType, FloorCollision, impactPoint);
        }

        public override void FloorCollision(Vector2 impactPoint)
        {
            if (!collided) CreateImpact(impactPoint);
            BackToGun();
        }
        protected void CreateImpact(Vector2 impactPoint)
        {
            if (properties.ImpactPrefab)
            {
                collided = true;
                GameObject impact = Instantiate(properties.ImpactPrefab, impactPoint, Quaternion.identity, null);
                bool hasConfig = impact.TryGetComponent<ImpactPrefabConfig>(out var config);
                if (hasConfig)
                    config.Init(properties.ImpactConfig);
            }
        }
        public void TryDoDamage(Health health, WeaponType beamType)
        {
            switch (beamType)
            {
                case WeaponType.Beam:
                    if (!health.inv.beams) health.Take(Damage);
                    else rejected = true;
                    break;
                case WeaponType.Plasma:
                    if (!health.inv.plasma) health.Take(Damage);
                    else rejected = true;
                    break;
                case WeaponType.Missile:
                    if (!health.inv.missiles) health.Take(Damage);
                    else rejected = true;
                    break;
                case WeaponType.SuperMissile:
                    if (!health.inv.supers) health.Take(Damage);
                    else rejected = true;
                    break;
                case WeaponType.Bomb:
                    if (!health.inv.bombs) health.Take(Damage);
                    break;
                case WeaponType.PowerBomb:
                    if (!health.inv.powerBombs) health.Take(Damage);
                    break;
                case WeaponType.Spazer:
                    if (!health.inv.spazer) health.Take(Damage);
                    break;
            }
            health.OnSideDamage(transform.position.x);
        }
        public WeaponData GetProperties()
        {
            return properties;
        }
        protected Vector2 GetImpactPoint(string layerMaskName = "Ground")
        {
            return Physics2D.BoxCast(collider.bounds.center, collider.bounds.size, 0, Direction, collider.bounds.size.x, LayerMask.GetMask(layerMaskName)).point;
        }
        private void ConfigParent()
        {
            if (parent != null)
            {
                transform.position = parent.position;
                transform.eulerAngles = parent.eulerAngles;
            }
        }
        protected void OnBecameVisible()
        {
            IsVisible = true;
        }
        protected void OnBecameInvisible()
        {
            IsVisible = false;
            if (!collided) BackToGun();
        }
    }
}
public enum WeaponType { Missile, SuperMissile, Beam, IceBeam, Plasma, Bomb, PowerBomb, Spazer, Screw, Speed }