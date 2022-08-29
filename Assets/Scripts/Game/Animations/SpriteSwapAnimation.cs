using System.Collections;
using UnityEngine;
namespace MetroidDX.Game.Animations
{
    /// <summary>
    /// Swaps between 2 sprites, used in items and reserves
    /// </summary>
    public class SpriteSwapAnimation : MonoBehaviour
    {
        [SerializeField] float timeAnimation;
        [SerializeField] Sprite[] sprites;
        private SpriteRenderer spriteRenderer;

        private void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        private void OnBecameVisible()
        {
            StartCoroutine("StartAnimation");
        }
        private void OnBecameInvisible()
        {
            StopCoroutine("StartAnimation");
        }
        IEnumerator StartAnimation()
        {
            while (true)
            {
                spriteRenderer.sprite = sprites[0];
                yield return new WaitForSeconds(timeAnimation / 2);
                spriteRenderer.sprite = sprites[1];
                yield return new WaitForSeconds(timeAnimation / 2);
            }
        }
    }
}