using System.Collections;
using MetroidDX.GameInput;
using MetroidDX.Player;
using UnityEngine;

namespace MetroidDX.Events
{
    public class GravityPickUp : MonoBehaviour
    {
        [SerializeField] float timeAnimation;
        private AudioSource audioSource;
        private SpriteRenderer spriteRenderer;
        private PlayerController playerController;
        private void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            audioSource = GetComponent<AudioSource>();
        }
        private void OnTransformParentChanged()
        {
            spriteRenderer.enabled = true;
            playerController = PlayerScriptsRefs.current.playerController;
            playerController.ResetState();
            playerController.SetAnimation(14, true);
            playerController.SetTransformCenter(transform.position);
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            PauseInput.instance.Disable();
            GameMenuInput.instance.Disable();
            StartCoroutine("StartAnimation");
        }
        IEnumerator StartAnimation()
        {
            audioSource.Play();
            //expand
            for (float i = 0; i < timeAnimation / 2; i += Time.deltaTime)
            {
                transform.localScale = new Vector3(i, i, 0);
                yield return null;
            }

            for (float i = timeAnimation; i >= timeAnimation / 2; i -= Time.deltaTime)
            {
                transform.localScale = new Vector3(i * 2, i * 2, 0);
                yield return null;
            }
            playerController.ResetState();
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
            PauseInput.instance.Enable();
            GameMenuInput.instance.Enable();
            Destroy(gameObject);
        }
    }
}