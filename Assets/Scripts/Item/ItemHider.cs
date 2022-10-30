using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Game.Scenario.Items
{
    /// <summary>
    /// This class requires to be part of parent gameobject of any reserve or
    /// item to hide.
    /// </summary>
    public class ItemHider : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;
        private bool isDissolving;
        private void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            ShowItem(false);
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<IPlayerWeapon>() != null && !isDissolving && enabled)
            {
                StartCoroutine(nameof(Dissolve));
                isDissolving = true;
                ShowItem(true);
            }
        }
        private void Disable()
        {
            GetComponent<BoxCollider2D>().enabled = false;
            enabled = false;
            spriteRenderer.enabled = false;
        }
        private void ShowItem(bool enabled) => gameObject.GetChild(0).SetActive(enabled);
        IEnumerator Dissolve()
        {
            float fade = 1;

            while (fade > 0)
            {
                spriteRenderer.material.SetFloat("_Fade", fade -= Time.deltaTime);
                yield return null;
            }
            Disable();
        }
    }
}
