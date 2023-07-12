using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
using System.Linq;
namespace MetroidDX.Game.Scenario
{
    public class CrumbleBlock : MonoBehaviour
    {
        #region Properties
        [SerializeField] string[] tags;
        [SerializeField] protected string mainTag;
        private SpriteRenderer spriteRenderer, childRenderer;
        protected Animator anim;
        #endregion
        #region Unity methods
        protected void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            anim = GetComponent<Animator>();
            childRenderer = GetComponentInChildren<SpriteRenderer>();
        }
        #endregion
        public void CheckCollision(string tag, System.Action<Vector2> onCollide, Vector2 impactPoint)
        {
            if (tag.Equals(mainTag))
            {
                anim.SetTrigger("Destroy");
                onCollide?.Invoke(impactPoint);
                return;
            }
            if (tags.Length == 0)
            {
                onCollide?.Invoke(impactPoint);
                return;
            }
            if (tags.Any(element => tag.Equals(element)))
            {
                anim.SetBool("Show", true);
                onCollide?.Invoke(impactPoint);
            }
        }
        protected void CheckCollisionTag(string tag)
        {
            if (tags.Any(element => tag.Equals(element)))
                anim.SetBool("Show", true);
        }
        #region Private methods

        private void DeactivatingBlock()
        {
            GameEvents.instance.OnCrumble?.Invoke(transform.position);
            Destroy(gameObject);
        }
        #endregion
    }
}