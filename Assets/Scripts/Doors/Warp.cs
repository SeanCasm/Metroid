using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game;
using MetroidDX.Game.UI.Animations;
using MetroidDX.GameInput;
using MetroidDX.Player;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Audio;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace MetroidDX.Game.Interactable
{
    public class Warp : MonoBehaviour
    {
        [SerializeField] AssetReference nextzone;
        [SerializeField] AudioMixerGroup sounds;
        [SerializeField] Transform exit;
        private CameraTransition cameraTransition;
        private GameObject currentZone;
        private PlayerController playerController;
        private float vol;

        void Start()
        {
            currentZone = transform.root.gameObject;
            if (transform.parent.localScale.x > 0) cameraTransition = CameraTransition.Left;
            else cameraTransition = CameraTransition.Right;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                sounds.audioMixer.GetFloat("SE volume", out vol);
                sounds.audioMixer.SetFloat("SE volume", -80);
                playerController = other.GetComponentInParent<PlayerController>();
                playerController.enabled = false;
                FadeAnimationWorld.instance.StartFadeIn();
                WarpAnimationCamera.current.MoveTo(cameraTransition);
                StartCoroutine("Resume");
                PauseInput.instance.Disable();
            }
        }
        private void OnDisable()
        {
            nextzone.InstantiateAsync().Completed -= SetCurrentScenario;
        }
        private void SetCurrentScenario(AsyncOperationHandle<GameObject> g)
        {
            Addressables.Release<GameObject>(SceneHandler.current.scenario);
            SceneHandler.current.scenario = g.Result;
        }
        IEnumerator Resume()
        {
            yield return new WaitForSecondsRealtime(.5f);

            playerController.SetTransformCenter(new Vector3(exit.position.x, playerController.transform.position.y, 0));
            transform.SetParent(null);
            currentZone.SetActive(false);
            nextzone.InstantiateAsync().Completed += (g) => { SetCurrentScenario(g); };
            playerController.enabled = true;
            yield return new WaitForSecondsRealtime(2f);
            sounds.audioMixer.SetFloat("SE volume", vol);
            PauseInput.instance.Enable();
            Destroy(currentZone);
            Destroy(gameObject);
        }
    }
}
