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
        private PlayerController playerController;
        private float volume, verticalOffset;
        private bool isHorizontal;
        private void Start()
        {
            CheckIfIsHorizontal();
        }
        private void CheckIfIsHorizontal()
        {
            float zRotation = transform.parent.eulerAngles.z;
            isHorizontal = zRotation == 0 || zRotation == 180;
            bool isLookingDown = zRotation == -90;

            if (zRotation == -90 || zRotation == 90)
                isHorizontal = false;

            if (!isHorizontal)
                verticalOffset = isLookingDown ? .32f : -.16f;
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                sounds.audioMixer.GetFloat(Utilities.volumeMixerName, out volume);
                sounds.audioMixer.SetFloat(Utilities.volumeMixerName, -80);
                playerController = other.GetComponentInParent<PlayerController>();
                playerController.OnWarp();
                Pause.current.Disable();
                Time.timeScale = 0;
                FadeAnimationWorld.instance.StartFadeIn(
                    () =>
                    {
                        float xPosition = exit.position.x;
                        float yPosition = playerController.TransformPosition.y;
                        if (!isHorizontal)
                        {
                            xPosition = playerController.TransformPosition.x;
                            yPosition = exit.position.y + verticalOffset;
                        }
                        Vector2 newPosition = new(xPosition, yPosition);
                        playerController.SetTransformPosition(newPosition);
                        nextzone.InstantiateAsync().Completed += (AsyncOperationHandle<GameObject> g) => { SetCurrentScenario(g); };
                        GameEvents.instance.DoorEnter(camSlide.position, FadeOut, isHorizontal);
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
                    sounds.audioMixer.SetFloat(Utilities.volumeMixerName, volume);
                    Pause.current.Enable();
                    playerController.enabled = true;
                    GameEvents.instance.CameraSlideCompleted();
                }
            );
        }
        private void SetCurrentScenario(AsyncOperationHandle<GameObject> g)
        {
            RuntimeData.instance.UnloadScenario();
            CurrentZone c = RuntimeData.instance.LoadScenarioToRuntimeData(g.Result);
            GameEvents.instance.RoomChange(c);
        }
    }
}
