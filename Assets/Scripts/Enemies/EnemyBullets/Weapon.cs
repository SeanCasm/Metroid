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
        public Vector2 ImpactPoint { get; private set; }
        protected Collider2D collider;
        protected bool collided;
        protected void Start()
        {
            collider = GetComponent<Collider2D>();
        }
        protected override void OnEnable()
        {
            base.TryInstantiateSound();
            collided = false;
            if (Parent != null)
                transform.position = Parent.position;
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
            gameObject.SetActive(false);
        }
        public void AddGroundCollisionListener(UnityAction call)
        {
            onGroundCollision.AddListener(call);
        }
        public void SetRotationAndApplyDirection(Vector3 direction)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
            transform.localScale = Vector2.one;
            Direction = direction;
        }

        protected void OnTriggerEnter2D(Collider2D collision)
        {
            GameObject collisionGameObject = collision.gameObject;
            switch (collision.tag)
            {
                case Utilities.groundTag:
                    Vector2 groundImpactPoint = GetImpactPoint();
                    if (collisionGameObject.name != "freezed")
                        FloorCollision(groundImpactPoint);
                    return;
                case Utilities.crumbleTag:
                    Vector2 crumbleImpactPoint = GetImpactPoint();
                    collisionGameObject.GetComponent<CrumbleBlock>().Break(beamType, FloorCollision, crumbleImpactPoint);
                    return;
                case Utilities.playerTag:
                    var health = collisionGameObject.GetComponentInParent<Health>();
                    ImpactPoint = GetImpactPoint("Player");
                    if (health != null)
                    {
                        onPlayerCollision?.Invoke(collision);
                        TryHitPlayer(collision);
                        if (!collided) CreateImpact(ImpactPoint);
                        if (rejected) Reject();
                        BackToGun();
                    }
                    return;
            }

            bool isPlayerWeapon = collisionGameObject.TryGetComponent(out Player.Weapon.Weapon weapon);

            if (isPlayerWeapon)
            {
                weapon.FloorCollision(ImpactPoint);

                if (dropeable)
                    DropManager.instance.TryToDrop(transform.position, dropProbs);
                if (!canSurviveBeamImpact)
                    BackToGun();
                return;
            }
        }
        protected Vector2 GetImpactPoint(string layerMaskName = "Ground")
        {
            return Physics2D.BoxCast(collider.bounds.center, collider.bounds.size, 0, Direction, collider.bounds.size.x, LayerMask.GetMask(layerMaskName)).point;
        }
        void CreateImpact(Vector2 impactPoint)
        {
            if (ImpactPrefab)
            {
                GameObject impact = Instantiate(ImpactPrefab, impactPoint, Quaternion.identity, null);
                var config = impact.GetComponent<ImpactPrefabConfig>();
                config.Init(properties.ImpactConfig);
            }
        }
        protected void TryHitPlayer(Collider2D collision)
        {
            PlayerKnockBack playerKnockBack = collision.GetComponent<PlayerKnockBack>();
            playerKnockBack.TryHitPlayer(Damage, transform.position.x);
        }
        protected virtual void FixedUpdate()
        {
            rigid.velocity = Direction * Speed;
        }
        public override void FloorCollision(Vector2 impactPoint)
        {
            if (!collided)
            {
                onGroundCollision?.Invoke();
                CreateImpact(impactPoint);
            }
            base.BackToGun();
        }

        public void ApplyNewProperties(WeaponData weaponData)
        {
            this.properties = weaponData;
            rigid = GetComponent<Rigidbody2D>();
        }
    }
}