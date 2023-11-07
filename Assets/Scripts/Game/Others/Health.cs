using System.Collections;
using MetroidDX.Enemies;
using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Game
{
    public abstract class Health<T> : MonoBehaviour
    {
        [SerializeField] protected T health;
        [SerializeField] protected UnityEvent OnDeath;
        [Header("Default invulnerabilities")]
        public InvulnerableFields inv;
        public T maxHealth { get; set; }
        public T MyHealth { get => health; set => health = value; }
        protected SpriteRenderer _renderer;
        protected Rigidbody2D rb2d;
        protected Animator anim;
        protected AudioSource audioSource;
        public abstract void Take(T damage);
        public abstract void SetDide(float side);
    }
    public interface IFreezeable
    {
        bool unFreezing { get; set; }
        bool freezed { get; set; }
        void FreezeMe();
        void Unfreeze();
        IEnumerator FreezeVisualFeedBack();
    }
}