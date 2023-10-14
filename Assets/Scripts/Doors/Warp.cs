using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Game.UI;
using MetroidDX.Game.UI.Animations;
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
        [SerializeField] float upsideDownYOffset = .1f, upwardsYOffset = 0;
        private PlayerController playerController;
        private float vol;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                sounds.audioMixer.GetFloat("SE volume", out vol);
                sounds.audioMixer.SetFloat("SE volume", -80);
                playerController = other.GetComponentInParent<PlayerController>();
                playerController.enabled = false;
                playerController.Rigid.velocity = Vector2.zero;
                playerController.RevokeSlow();
                Pause.current.Disable();
                Time.timeScale = 0;
                FadeAnimationWorld.instance.StartFadeIn(
                    () =>
                    {
                        Vector2 posUpside = new(playerController.transform.position.x, exit.position.y - upsideDownYOffset);
                        Vector2 posUpwards = new(playerController.transform.position.x, exit.position.y - upwardsYOffset);
                        switch (transform.eulerAngles.z)
                        {
                            case 0:
                                playerController.SetTransformCenter(new Vector3(exit.position.x, playerController.transform.position.y, 0));
                                break;
                            case 90:
                                playerController.SetTransformCenter(posUpside);
                                break;
                            case 270:
                                playerController.SetTransformCenter(posUpwards);
                                break;
                        }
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
                }
            );
        }
        private void SetCurrentScenario(AsyncOperationHandle<GameObject> g)
        {
            RuntimeData.instance.UnloadScenario();
            CurrentZone c = RuntimeData.instance.LoadScenarioToRuntimeData(g);
            GameEvents.instance.RoomChange(c);
        }
    }
}
