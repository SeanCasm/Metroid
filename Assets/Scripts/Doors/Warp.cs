using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Game.Map;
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
                        transform.parent.SetParent(null);
                        RuntimeData.instance.Scenario.scenarioRef.SetActive(false);
                        Destroy(RuntimeData.instance.Scenario.scenarioRef);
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
            Addressables.Release<GameObject>(RuntimeData.instance.Scenario.scenarioRef);
            string scenarioPrefabName = g.Result.name.Split("(")[0];
            RuntimeData.instance.Scenario = new CurrentZone(g.Result, scenarioPrefabName);
            GameEvents.instance.RoomChange(scenarioPrefabName);
            GameEvents.instance?.OnFluidRendered(false);
        }
    }
}
