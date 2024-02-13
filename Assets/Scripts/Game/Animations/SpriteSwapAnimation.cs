using System.Collections;
using UnityEngine;

namespace MetroidDX.Game.Animations
{
    public class SpriteSwapAnimation : MonoBehaviour
    {
        [Tooltip("Frame per seconds for this animation")]
        [SerializeField] protected float frameRate = 12;
        [SerializeField] protected Sprite[] sprites;
        [Tooltip("Kill this object after animation first iteration ends")]
        [SerializeField] protected bool killObject;

        protected void Start()
        {
            StartCoroutine(nameof(StartAnimation));
        }
        public void CancelAnimation()
        {
            StopAllCoroutines();
        }
        protected virtual IEnumerator StartAnimation()
        {
            yield return null;
        }

    }
}