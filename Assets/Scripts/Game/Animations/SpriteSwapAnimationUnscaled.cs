using UnityEngine.UI;
using System.Collections;
using UnityEngine;

namespace MetroidDX.Game.Animations
{
    public class SpriteSwapAnimationUnscaled : SpriteSwapAnimation
    {
        private Image imageRenderer;
        private SpriteRenderer spriteRenderer;
        private delegate void SetSprite(Sprite sprite);
        SetSprite setSprite;
        private void OnEnable()
        {
            if (setSprite == null)
            {
                bool hasImage = TryGetComponent(out imageRenderer);
                if (!hasImage)
                {
                    TryGetComponent(out spriteRenderer);
                    setSprite = SetSpriteRendererSprite;
                }
                else
                {
                    setSprite = SetImageSprite;
                }
            }

            base.Start();
        }
        private void OnDisable()
        {
            StopAllCoroutines();
        }
        void SetImageSprite(Sprite sprite)
        {
            imageRenderer.sprite = sprite;
        }
        void SetSpriteRendererSprite(Sprite sprite)
        {
            spriteRenderer.sprite = sprite;
        }
        protected override IEnumerator StartAnimation()
        {
            int index = 0;
            if (killObject)
            {
                while (index < sprites.Length)
                {
                    setSprite(sprites[index]);
                    yield return new WaitForSecondsRealtime(1 / frameRate);
                    index++;
                }
                Destroy(gameObject);
            }
            else
            {
                while (true)
                {
                    setSprite(sprites[index]);
                    yield return new WaitForSecondsRealtime(1 / frameRate);
                    index++;
                    if (index == sprites.Length)
                        index = 0;
                }
            }
        }
    }
}