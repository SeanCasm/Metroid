using MetroidDX.Game;
using MetroidDX.Game.Weapon;
using MetroidDX.Player;
using UnityEngine;
using UnityEngine.Events;

namespace MetroidDX.Enemies
{
    public class Weapon : WeaponBase<int>
    {
        [SerializeField] protected float speed;
        [SerializeField] bool canSurviveBeamImpact = true;
        [SerializeField] GameObject collisionParticles;
        [SerializeField] UnityEvent<Collider2D> onPlayerCollision;
        [SerializeField] UnityEvent onGroundCollision;

        [Header("Drop settings")]
        [SerializeField] bool dropeable;
        [SerializeField] DropProbs dropProbs;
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
                case Utilities.playerTag:
                    onPlayerCollision?.Invoke(collision);
                    InstantiateParticles();
                    SetCollisionDamage(collision);
                    break;
                case Utilities.groundTag:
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
            rigid.velocity = Direction * speed;
        }
    }
}