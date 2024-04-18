using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Game.Weapon
{
    public class WeaponBase<T> : MonoBehaviour, IPooleable
    {
        [Header("Weapon settings")]
        [SerializeField] protected bool pooleable;
        [SerializeField] protected T damage;
        [SerializeField] protected float lifeTime;
        [SerializeField] protected GameObject startSound;
        public Vector3 Direction { get; set; } = Vector3.right;
        public T Damage => damage;
        protected Transform parent;
        public Transform Parent { get => parent; set => parent = value; }

        protected Rigidbody2D rigid;
        protected void Start()
        {
            rigid = GetComponent<Rigidbody2D>();
        }
        protected void OnEnable()
        {
            if (startSound != null) Instantiate(startSound);
        }

        public void SetPooleable(bool isPooleable)
        {
            pooleable = isPooleable;
        }
    }

}
