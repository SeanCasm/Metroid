using System.Collections;
using MetroidDX.Game.UI;
using MetroidDX.GameInput;
using MetroidDX.Player;
using UnityEngine;

namespace MetroidDX.Events
{
    public class GravityPickUp : MonoBehaviour
    {
        [SerializeField] string suitName = "gravity";
        [Header("Animation")]
        [SerializeField] float timeAnimation;
        [SerializeField] float maxScale = 5;
        private AudioSource audioSource;
        private SpriteRenderer spriteRenderer;
        private void OnEnable()
        {
            GameEvents.instance.OnSuitPickUp += OnPlayerEnter;
        }
        private void OnDisable()
        {
            GameEvents.instance.OnSuitPickUp -= OnPlayerEnter;
        }
        private void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            audioSource = GetComponent<AudioSource>();
        }
        private void OnPlayerEnter(string suitName)
        {
            if (suitName == this.suitName)
            {
                spriteRenderer.enabled = true;
                transform.SetParent(null);
                var playerController = FindObjectOfType<PlayerController>();
                playerController.OnSave(transform.position, timeAnimation);

                var playerHealth = playerController.GetComponent<PlayerHealth>();
                playerHealth.Invulnerable = true;
                HandCannonInput.instance.Disable();
                Pause.current.Disable();
                StartCoroutine(StartAnimation(playerHealth));
            }
        }
        IEnumerator StartAnimation(PlayerHealth playerHealth)
        {
            audioSource.Play();
            float splitTime = timeAnimation / 2;
            float elapsedTime = 0;
            while (elapsedTime <= splitTime)
            {
                float size = Mathf.Lerp(0, maxScale, elapsedTime / splitTime);
                transform.localScale = Vector2.one * size;
                yield return new WaitForEndOfFrame();
                elapsedTime += Time.deltaTime;
            }
            elapsedTime = 0;
            while (elapsedTime <= splitTime)
            {
                float alpha = Mathf.Lerp(1, 0, elapsedTime / splitTime);
                Color spriteColor = spriteRenderer.color;
                spriteRenderer.color = new(spriteColor.r, spriteColor.g, spriteColor.b, alpha);

                float y = transform.localScale.y;
                float newYScale = Mathf.Lerp(y, 0, elapsedTime / splitTime);
                transform.localScale = new(transform.localScale.x, newYScale);
                yield return new WaitForEndOfFrame();
                elapsedTime += Time.deltaTime;
            }
            playerHealth.Invulnerable = false;
            Destroy(gameObject);
        }
    }
}