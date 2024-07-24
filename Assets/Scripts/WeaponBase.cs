using MetroidDX.Player.Weapon;
using UnityEngine;
namespace MetroidDX.Game.Weapon
{
    public class WeaponBase : MonoBehaviour, IPooleable, IRejectable, IVisibleObject
    {
        [Header("Weapon settings")]
        [SerializeField] protected WeaponData properties;
        [SerializeField] protected WeaponType beamType;
        [SerializeField] protected bool pooleable;
        public Vector2 Direction { get; set; } = Vector2.right;
        public int Damage { get => properties.Damage; set => properties.Damage = value; }
        public float Speed { get => properties.Speed; set => properties.Speed = value; }
        public float Lifetime { get => properties.Lifetime; set => properties.Lifetime = value; }

        public Transform Parent { get => parent; set => parent = value; }
        public bool IsVisible { get; set; }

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
        protected void ResetSpeed()
        {
            Speed = properties.Speed;
        }
        public void SetPooleable(bool isPooleable)
        {
            pooleable = isPooleable;
        }
        public virtual void Reject()
        {
            if (properties.RejectPrefab)
                Instantiate(properties.RejectPrefab);
        }

        public virtual void FloorCollision(Vector2 impactPoint)
        {

        }
        protected virtual void BackToGun()
        {
            rejected = false;

            if (!pooleable || !parent)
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
