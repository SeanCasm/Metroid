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
        [SerializeField] bool canSurviveBeamImpact = true;
        [SerializeField] GameObject collisionParticles;
        [SerializeField] UnityEvent<Collider2D> onPlayerCollision;
        [SerializeField] UnityEvent onGroundCollision;

        [Header("Drop settings")]
        [SerializeField] bool dropeable;
        [SerializeField] DropProbs dropProbs;
        public Transform parent { get; set; }
        public UnityEvent GroundCollision { get => onGroundCollision; set => onGroundCollision = value; }
        public Vector2 ImpactPoint { get; private set; }
        protected new void OnEnable()
        {
            if (startSound != null) Instantiate(startSound);
            Invoke(nameof(BackToShootPoint), lifeTime);
        }
        protected void OnBecameInvisible()
        {
            BackToShootPoint();
        }
        protected void BackToShootPoint()
        {
            if (parent == null || !pooleable)
            {
                Destroy(gameObject);
                return;
            }

            transform.position = parent.position;
            transform.SetParent(parent);
            gameObject.SetActive(false);
        }

        protected void OnTriggerEnter2D(Collider2D collision)
        {
            bool isPlayerWeapon = collision.TryGetComponent(out Player.Weapon.Projectil weapon);
            ImpactPoint = collision.ClosestPoint(transform.position);

            if (isPlayerWeapon)
            {
                InstantiateParticles();
                weapon.FloorCollision(ImpactPoint);

                if (dropeable && !canSurviveBeamImpact)
                {
                    DropManager.instance.TryToDrop(transform.position, dropProbs);
                    BackToShootPoint();
                    return;
                }

                if (!canSurviveBeamImpact)
                {
                    BackToShootPoint();
                    return;
                }
            }

            switch (collision.tag)
            {
                case "Player":
                    onPlayerCollision?.Invoke(collision);
                    InstantiateParticles();
                    SetCollisionDamage(collision);
                    break;
                case "Suelo":
                    GroundCollision?.Invoke();
                    InstantiateParticles();
                    BackToShootPoint();
                    break;

            }
            void InstantiateParticles()
            {
                if (collisionParticles)
                    Instantiate(collisionParticles, ImpactPoint, Quaternion.identity);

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