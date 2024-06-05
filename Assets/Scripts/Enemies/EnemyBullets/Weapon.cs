using MetroidDX.Game;
using MetroidDX.Game.Scenario;
using MetroidDX.Game.Weapon;
using MetroidDX.Player;
using MetroidDX.Player.Weapon;
using UnityEngine;
using UnityEngine.Events;

namespace MetroidDX.Enemies
{
    public class Weapon : WeaponBase
    {
        [SerializeField] bool canSurviveBeamImpact = true;
        [SerializeField] UnityEvent<Collider2D> onPlayerCollision;
        [SerializeField] UnityEvent onGroundCollision;

        [Header("Drop settings")]
        [SerializeField] bool dropeable;
        [SerializeField] DropProbs dropProbs;
        GameObject ImpactPrefab { get => properties.ImpactPrefab; set => properties.ImpactPrefab = value; }
        public UnityEvent GroundCollision { get => onGroundCollision; set => onGroundCollision = value; }
        public Vector2 ImpactPoint { get; private set; }
        protected bool collided;
        protected override void OnEnable()
        {
            base.TryInstantiateSound();
            collided = false;
            Invoke(nameof(BackToGun), Lifetime);
        }
        protected void OnBecameInvisible()
        {
            if (!collided) BackToGun();
        }
        protected override void BackToGun()
        {
            collided = true;
            if (Parent == null || !pooleable)
            {
                Destroy(gameObject);
                return;
            }

            transform.position = Parent.position;
            transform.SetParent(Parent);
            gameObject.SetActive(false);
        }
        public void SetRotationAndApplyDirection(float angle)
        {
            transform.eulerAngles = new Vector3(0, 0, angle);
            Direction = transform.right;
        }

        protected void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag(Utilities.playerTag))
            {
                CheckCollisions(collision);
                return;
            }
            bool isPlayerWeapon = collision.TryGetComponent(out WeaponBase weapon);
            collision.TryGetComponent(out Health health);
            bool hasShield = collision.TryGetComponent(out IShield shield);
            ImpactPoint = collision.ClosestPoint(transform.position);

            if (isPlayerWeapon)
            {
                weapon.FloorCollision(ImpactPoint);

                if (dropeable && !canSurviveBeamImpact)
                {
                    DropManager.instance.TryToDrop(transform.position, dropProbs);
                    BackToGun();
                    return;
                }

                if (!canSurviveBeamImpact)
                {
                    BackToGun();
                    return;
                }
            }
            else if (hasShield)
            {
                rejected = shield.CheckRejection(this);
                if (!collided && rejected)
                {
                    RejectImpact(ImpactPoint);
                }
                else if (!collided)
                {
                    InstantiateImpactAndConfig(ImpactPoint);
                    BackToGun();
                }
            }
            else if (health == null)
            {
                RejectImpact(ImpactPoint);
            }
            else if (health != null)
            {
                TryDoDamage(health);
                if (!collided) InstantiateImpactAndConfig(ImpactPoint);
                if (rejected) Reject();
                BackToGun();
            }

            switch (collision.tag)
            {
                case Utilities.playerTag:
                    onPlayerCollision?.Invoke(collision);
                    CreateImpact();
                    SetCollisionDamage(collision);
                    break;
                case Utilities.groundTag:
                    GroundCollision?.Invoke();
                    CreateImpact();
                    BackToGun();
                    break;

            }

        }
        void RejectImpact(Vector2 impactPoint)
        {
            InstantiateImpactAndConfig(impactPoint);
            Reject();
            BackToGun();
        }
        void CreateImpact()
        {
            if (ImpactPrefab)
                Instantiate(ImpactPrefab, ImpactPoint, Quaternion.identity);
        }
        protected void SetCollisionDamage(Collider2D collision)
        {
            PlayerKnockBack playerKnockBack = collision.GetComponent<PlayerKnockBack>();
            playerKnockBack.TryHitPlayer(Damage, transform.position.x);
            CreateImpact();
            BackToGun();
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
        protected virtual void FixedUpdate()
        {
            rigid.velocity = Direction * Speed;
        }
        public override void FloorCollision(Vector2 impactPoint)
        {
            if (!collided) InstantiateImpactAndConfig(impactPoint);
            base.BackToGun();
        }
        void InstantiateImpactAndConfig(Vector2 impactPoint)
        {
            var impact = Instantiate(properties.ImpactPrefab, impactPoint, Quaternion.identity, null);
            var config = impact.GetComponent<ImpactPrefabConfig>();
            config.Init(properties.ImpactConfig);
        }
        public void ApplyNewProperties(WeaponData weaponData)
        {
            this.properties = weaponData;
        }
    }
}