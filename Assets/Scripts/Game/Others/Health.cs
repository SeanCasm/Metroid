using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Game.Health
{
    public abstract class Health<T> : MonoBehaviour
    {
        [SerializeField] protected T health;
        public T maxHealth { get; set; }
        public T MyHealth { get => health; set => health = value; }
        protected SpriteRenderer _renderer;
        protected Rigidbody2D rb2d;
        protected Animator anim;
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