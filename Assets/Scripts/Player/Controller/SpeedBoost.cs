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
        public void MaterialFade(bool value)
        {
            if (value) { spriteRenderer.material = boostMaterial; StartCoroutine(nameof(Fade)); }
            else { spriteRenderer.material = defaultMaterial; StopCoroutine(nameof(Fade)); }
        }
        public void StartTail()
        {
            if (!isInvoking)
            {
                SetSpeedOnce(true);
                StartCoroutine(nameof(Ghost));
                isInvoking = true;
            }
        }
        protected void SetSpeedOnce(bool value)
        {
            spriteRenderer.material.SetFloat("_Fade", 1f);
            if (value) { spriteRenderer.material = boostMaterial; }
            else { spriteRenderer.material = defaultMaterial; }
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
        protected IEnumerator Ghost()
        {
            while (true)
            {
                GameObject gg = Instantiate(ghost, new Vector3(transform.position.x, transform.position.y + yOffset), Quaternion.identity, null);
                gg.transform.eulerAngles = transform.parent.eulerAngles;
                Ghost g = gg.GetComponent<Ghost>();
                yield return new WaitForEndOfFrame();
                g.SetSprite(spriteRenderer.sprite, spriteRenderer.flipX);
                yield return new WaitForSeconds(invokeRate);
            }
        }
    }
}