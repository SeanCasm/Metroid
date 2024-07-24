using System.Collections;
using MetroidDX.Events;
using MetroidDX.Scriptables;
using UnityEngine;
using UnityEngine.Events;

namespace MetroidDX.Game.Scenario.Items
{
    public class Collectable : MonoBehaviour
    {
        [SerializeField] protected ItemInfo itemInfo;
        [SerializeField] UnityEvent ActivateEvent;
        public ItemInfo ItemInformation { get => itemInfo; }
        #region Unity Methods

        protected void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag(Utilities.playerTag) && enabled)
            {
                GameEvents.instance.ItemPickUp();

                CollectorManager.instance.HandlePickupItem(this);
                ActivateEvent?.Invoke();
                StartCoroutine(nameof(FadeOut));
            }
        }
        protected void DestroyRegisteredItem(bool isRegistered)
        {
            if (isRegistered)
            {
                if (GetComponentInParent<ItemHider>() != null)
                    Destroy(transform.parent.gameObject);
                else
                    Destroy(gameObject);
            }
            else
            {
                if (GetComponentInParent<ItemHider>() != null)
                    gameObject.SetActive(false);
            }
        }
        #endregion
        IEnumerator FadeOut()
        {
            float timeElapsed = 0;
            float time = .5f;
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            while (timeElapsed < time)
            {
                float alpha = Mathf.Lerp(1, 0, timeElapsed / time);
                spriteRenderer.color = new(1, 1, 1, alpha);
                transform.localScale = Vector2.one * alpha;
                yield return null;
                timeElapsed += Time.deltaTime;
            }
            Destroy(gameObject);
        }
    }
}