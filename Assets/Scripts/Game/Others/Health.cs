using MetroidDX.Enemies;
using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Game
{
    public abstract class Health : MonoBehaviour
    {
        [SerializeField] protected int health;
        [SerializeField] protected UnityEvent OnDeath;
        [SerializeField] protected UnityEvent OnDeathLate;
        [Header("Default invulnerabilities")]
        public InvulnerableFields inv;
        public int maxHealth { get; set; }
        public int MyHealth { get => health; set => health = value; }
        protected SpriteRenderer _renderer;
        protected Rigidbody2D rb2d;
        protected Animator anim;
        protected AudioSource audioSource;
        public abstract void Take(int damage);
        public abstract void OnSideDamage(float side);
    }

}