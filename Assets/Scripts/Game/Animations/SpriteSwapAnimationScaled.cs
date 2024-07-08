using System.Collections;
using UnityEngine;

namespace MetroidDX.Game.Animations
{
    public class SpriteSwapAnimationScaled : SpriteSwapAnimation
    {
        private SpriteRenderer spriteRenderer;
        private void OnEnable()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            StartCoroutine(nameof(StartAnimation));
        }
        private void OnDisable()
        {
            if (!killObject)
                StopAllCoroutines();
        }
        protected override IEnumerator StartAnimation()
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
                    yield return new WaitUntil(() => enabled);
                    spriteRenderer.sprite = sprites[index];
                    yield return new WaitForSeconds(1 / frameRate);
                    index++;
                    if (index == sprites.Length)
                        index = 0;
                }
            }
        }
    }
}