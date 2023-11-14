using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MetroidDX.Game.Animations
{
    public class SpriteSwapAnimation : MonoBehaviour
    {
        [Tooltip("Frame per seconds for this animation")]
        [SerializeField] float frameRate = 12;
        [SerializeField] Sprite[] sprites;
        [Tooltip("Kill this object after animation first iteration ends")]
        [SerializeField] bool killObject;
        [SerializeField] bool scaledTime = true;
        private SpriteRenderer spriteRenderer;
        private Image imageRenderer;

        private void Start()
        {
            if (scaledTime)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
                StartCoroutine(nameof(StartAnimation));
            }
            else
            {
                TryGetComponent(out imageRenderer);
                TryGetComponent(out spriteRenderer);
                if (imageRenderer != null)
                    StartCoroutine(nameof(StartAnimationUnscaled));
                else
                    StartCoroutine(nameof(StartAnimation));
            }

        }
        public void CancelAnimation()
        {
            StopAllCoroutines();
        }
        IEnumerator StartAnimation()
        {
            int index = 0;
            if (killObject)
            {
                while (index < sprites.Length)
                {
                    spriteRenderer.sprite = sprites[index];
                    yield return new WaitForSeconds(1 / frameRate);
                    index++;
                }
                Destroy(gameObject);
            }
            else
            {
                while (true)
                {
                    spriteRenderer.sprite = sprites[index];
                    yield return new WaitForSeconds(1 / frameRate);
                    index++;
                    if (index == sprites.Length)
                        index = 0;
                }
            }
        }
        IEnumerator StartAnimationUnscaled()
        {
            int index = 0;
            if (killObject)
            {
                while (index < sprites.Length)
                {
                    imageRenderer.sprite = sprites[index];
                    yield return new WaitForSecondsRealtime(1 / frameRate);
                    index++;
                }
                Destroy(gameObject);
            }
            else
            {
                while (true)
                {
                    imageRenderer.sprite = sprites[index];
                    yield return new WaitForSecondsRealtime(1 / frameRate);
                    index++;
                    if (index == sprites.Length)
                        index = 0;
                }
            }
        }
    }
}