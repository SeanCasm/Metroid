using System.Collections;
using MetroidDX.Player;
using UnityEngine;
public class CollectibleItem : MonoBehaviour
{
    [SerializeField] GameObject collectibleSound;
    [SerializeField] CollectibleType collectibleType;
    public int pointsRestoration;
    SpriteRenderer spriteRenderer;
    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (collectibleType != CollectibleType.Special)
            StartCoroutine(nameof(FadeOut));
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            HandCannon gun = collision.GetComponentInParent<HandCannon>();
            PlayerHealth pHealth = collision.GetComponentInParent<PlayerHealth>();

            switch (collectibleType)
            {
                case CollectibleType.Missile:
                    gun.UpdateMissiles(pointsRestoration);
                    break;
                case CollectibleType.SuperMissile:
                    gun.UpdateSupers(pointsRestoration);
                    break;
                case CollectibleType.SuperBomb:
                    gun.UpdateSuperBombs(pointsRestoration);
                    break;
                case CollectibleType.StickyBomb:
                    gun.UpdateStickyBombs(pointsRestoration);
                    break;
                case CollectibleType.Health:
                    pHealth.Add(pointsRestoration);
                    break;
                case CollectibleType.Special:
                    gun.SetFullCapacity();
                    pHealth.SetFullCapacity();
                    break;
            }
            Instantiate(collectibleSound);
            Destroy(gameObject);
        }
    }
    IEnumerator FadeOut()
    {
        float time = 3;
        float elapsedTime = 0;
        yield return new WaitForSeconds(5);
        while (elapsedTime <= time)
        {
            Color currentColor = spriteRenderer.color;
            float alpha = Mathf.Lerp(1, 0, elapsedTime / time);
            spriteRenderer.color = new(currentColor.r, currentColor.g, currentColor.b, alpha);
            yield return new WaitForEndOfFrame();
            elapsedTime += Time.deltaTime;
        }
        Destroy(gameObject);
    }
}
public enum CollectibleType { Missile, SuperMissile, SuperBomb, StickyBomb, Health, Special }
