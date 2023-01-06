using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using MetroidDX.Game.UI;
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
        [SerializeField] Transform exit, camSlide;
        private GameObject currentZone;
        private PlayerController playerController;
        private float vol;
        void Start()
        {
            currentZone = transform.root.gameObject;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                sounds.audioMixer.GetFloat("SE volume", out vol);
                sounds.audioMixer.SetFloat("SE volume", -80);
                playerController = other.GetComponentInParent<PlayerController>();
                playerController.enabled = false;
                playerController.rb.velocity = Vector2.zero;
                playerController.ApplySlow(false);
                Pause.current.Disable();
                Time.timeScale = 0;
                FadeAnimationWorld.instance.StartFadeIn(
                    () =>
                    {
                        transform.parent.SetParent(null);
                        currentZone.SetActive(false);
                        Destroy(currentZone);
                        if (transform.eulerAngles.z == 0)
                            playerController.SetTransformCenter(new Vector3(exit.position.x, playerController.transform.position.y, 0));
                        else
                            playerController.SetTransformCenter(new Vector3(playerController.transform.position.x, exit.position.y, 0));

                        nextzone.InstantiateAsync().Completed += (AsyncOperationHandle<GameObject> g) => { SetCurrentScenario(g); };
                        GameEvents.instance.DoorEnter(camSlide.position, FadeOut);
                    }
                );
            }
        }
        private void FadeOut()
        {
            FadeAnimationWorld.instance.StartFadeOut(
                () =>
                {
                    Time.timeScale = 1;
                    sounds.audioMixer.SetFloat("SE volume", vol);
                    Pause.current.Enable();
                    playerController.enabled = true;
                    GameEvents.instance?.OnFluidRendered(true);
                    Destroy(transform.parent.gameObject);
                }
            );
        }
        private void SetCurrentScenario(AsyncOperationHandle<GameObject> g)
        {
            Addressables.Release<GameObject>(SceneHandler.current.scenario);
            SceneHandler.current.scenario = g.Result;
            GameEvents.instance.RoomChange(g.Result.name.Split("(")[0]);
            GameEvents.instance?.OnFluidRendered(false);
        }
    }
}
