using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Game.Weapon
{
    public class WeaponBase<T> : MonoBehaviour
    {
        [Header("Weapon settings")]
        [SerializeField] protected T damage;
        [SerializeField] protected float lifeTime;
        [SerializeField] protected GameObject startSound;
        public Vector3 direction { get; set; } = Vector3.right;
        public T Damage => damage;

        protected Rigidbody2D rigid;
        protected void Start()
        {
            rigid = GetComponent<Rigidbody2D>();
        }
        protected void OnEnable()
        {
            if (startSound != null) Instantiate(startSound);
        }
    }

}
