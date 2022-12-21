using System.Collections;
using UnityEngine;

namespace MetroidDX.Player.Habilities
{
    public class SpeedBoost : MonoBehaviour
    {

        [SerializeField] protected GameObject ghost;
        [SerializeField] protected float fadeSpeed, invokeRate, yOffset;
        [SerializeField] protected Material boostMaterial, defaultMaterial;
        public bool isInvoking { get; protected set; }
        protected SpriteRenderer spriteRenderer;
        protected void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        public void StartTail()
        {
            if (!isInvoking)
            {
                CancelFade();
                StartFade();
                isInvoking = true;
                StartCoroutine(nameof(Tail));
            }
        }
        public void CancelTail()
        {
            if (isInvoking)
            {
                isInvoking = false;
            }
        }
        public void StartFade()
        {
            spriteRenderer.material = boostMaterial;
            spriteRenderer.material.SetFloat("_Fade", 1f);
            StartCoroutine(nameof(Fade));
        }
        public void CancelFade()
        {
            spriteRenderer.material.SetFloat("_Fade", 1f);
            spriteRenderer.material = defaultMaterial;
            StopCoroutine(nameof(Fade));
        }
        IEnumerator Fade()
        {
            while (spriteRenderer.material != defaultMaterial)
            {
                spriteRenderer.material.SetFloat("_Fade", .2f);
                yield return new WaitForSeconds(fadeSpeed);
                spriteRenderer.material.SetFloat("_Fade", 1f);
                yield return new WaitForSeconds(fadeSpeed);
            }
        }
        protected IEnumerator Tail()
        {
            while (isInvoking)
            {
                GameObject gg = Instantiate(ghost, new Vector3(transform.position.x, transform.position.y + yOffset), Quaternion.identity, null);
                gg.transform.eulerAngles = transform.parent.eulerAngles;
                Ghost g = gg.GetComponent<Ghost>();
                yield return new WaitForEndOfFrame();
                g.SetSprite(spriteRenderer.sprite, spriteRenderer.flipX);
                print("Ghost");
                yield return new WaitForSeconds(invokeRate);
            }
        }
    }
}