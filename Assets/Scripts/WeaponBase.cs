using MetroidDX.Player.Weapon;
using UnityEngine;
namespace MetroidDX.Game.Weapon
{
    public class WeaponBase : MonoBehaviour, IPooleable, IRejectable
    {
        [Header("Weapon settings")]
        [SerializeField] protected WeaponData properties;
        [SerializeField] protected WeaponType beamType;
        [SerializeField] protected bool pooleable;
        public Vector3 Direction { get; set; } = Vector3.right;
        public int Damage { get => properties.Damage; set => properties.Damage = value; }
        public float Speed { get => properties.Speed; set => properties.Speed = value; }
        public float Lifetime { get => properties.Lifetime; set => properties.Lifetime = value; }
        public WeaponType BeamType => beamType;
        public Transform Parent { get => parent; set => parent = value; }

        protected Transform parent;
        protected bool rejected;

        protected Rigidbody2D rigid;
        protected void Awake()
        {
            rigid = GetComponent<Rigidbody2D>();
        }
        protected virtual void OnEnable()
        {
            TryInstantiateSound();
        }
        protected void TryInstantiateSound()
        {
            GameObject startSound = properties.StartSound;
            if (startSound != null)
                Instantiate(startSound);
        }
        public void SetPooleable(bool isPooleable)
        {
            pooleable = isPooleable;
        }

        public void TryDoDamage(Health health)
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
                case WeaponType.PoweBomb:
                    if (!health.inv.powerBombs) health.Take(Damage);
                    break;
                case WeaponType.Spazer:
                    if (!health.inv.spazer) health.Take(Damage);
                    break;
            }
            health.SetDide(transform.position.x);
        }
        public virtual void Reject()
        {
            Instantiate(properties.RejectPrefab);
        }
        public virtual void FloorCollision(Vector2 impactPoint)
        {

        }
        protected virtual void BackToGun()
        {
            rejected = false;

            if (!pooleable)
            {
                Destroy(gameObject);
                return;
            }
            transform.SetParent(parent);
            transform.position = parent.position;
            gameObject.SetActive(false);
        }
    }

}
