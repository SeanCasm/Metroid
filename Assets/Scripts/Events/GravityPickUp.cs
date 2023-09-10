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
        [SerializeField] float sizeSpeed = 3;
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
                GameEssentials.current.playerController.OnSave(transform.position, timeAnimation);
                GameEssentials.current.playerHealth.invulnerable = true;
                HandCannonInput.instance.Disable();
                Pause.current.Disable();
                StartCoroutine("StartAnimation");
            }
        }
        IEnumerator StartAnimation()
        {
            audioSource.Play();
            //expand
            for (float i = transform.localScale.x; i < timeAnimation / 2; i += Time.deltaTime)
            {
                transform.localScale = new Vector3(i * sizeSpeed, i * sizeSpeed, 0);
                yield return null;
            }

            for (float i = timeAnimation / 2; i >= 0; i -= Time.deltaTime)
            {
                transform.localScale = new Vector3(i * sizeSpeed, i * sizeSpeed, 0);
                yield return null;
            }
            GameEssentials.current.playerHealth.invulnerable = false;
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
            Pause.current.Enable();
            Destroy(gameObject);
        }
    }
}