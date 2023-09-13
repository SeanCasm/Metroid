using System.Collections;
using UnityEngine;
namespace MetroidDX.Game.Animations
{
    public class SpriteSwapAnimation : MonoBehaviour
    {
        [Tooltip("Frame per seconds for this animation")]
        [SerializeField] float frameRate = 12;
        [SerializeField] Sprite[] sprites;
        [Tooltip("Kill this object after animation first iteration ends")]
        [SerializeField] bool killObject;
        private SpriteRenderer spriteRenderer;
        private void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            StartCoroutine(nameof(StartAnimation));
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
    }
}