using System.Collections;
using MetroidDX.GameInput;
using MetroidDX.Player;
using UnityEngine;

namespace MetroidDX.Events
{
    public class GravityPickUp : MonoBehaviour
    {
        [Header("Animation")]
        [SerializeField] float timeAnimation;
        [SerializeField] float sizeSpeed = 3;
        private AudioSource audioSource;
        private SpriteRenderer spriteRenderer;
        private void OnEnable()
        {
            GameEvents.instance.onGravityPickUp += OnPlayerEnter;
        }
        private void OnDisable()
        {
            GameEvents.instance.onGravityPickUp -= OnPlayerEnter;
        }
        private void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            audioSource = GetComponent<AudioSource>();
        }
        private void OnPlayerEnter()
        {
            spriteRenderer.enabled = true;
            PlayerController playerController = References.current.playerController;
            playerController.ResetState();
            playerController.OnEvent(transform.position, timeAnimation);
            HandCannonInput.instance.Disable();
            PauseInput.instance.Disable();
            GameMenuInput.instance.Disable();
            StartCoroutine("StartAnimation");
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
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
            PauseInput.instance.Enable();
            GameMenuInput.instance.Enable();
            Destroy(transform.parent.gameObject);
        }
    }
}