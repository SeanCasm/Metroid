using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Game.UI.Animations;
using MetroidDX.Player;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Audio;

namespace MetroidDX.Game.Interactable
{
    public class Warp : MonoBehaviour
    {
        [SerializeField] AssetReference nextzone;
        [SerializeField] AudioMixerGroup sounds;
        [SerializeField] Transform camSlide;
        [SerializeField] GameObject backCollider;
        private PlayerController playerController;
        private float volume;
        private void OnEnable()
        {
            GameEvents.instance.OnShinespark += DisableBackCollider;
        }
        private void OnDisable()
        {
            GameEvents.instance.OnShinespark -= DisableBackCollider;
        }
        void DisableBackCollider(bool activeShinespark)
        {
            backCollider.SetActive(!activeShinespark);
        }
        private bool IsHorizontal()
        {
            float zRotation = transform.parent.eulerAngles.z;
            return zRotation == 0 || zRotation == 180;
        }
        Vector2 GetExitPosition() => transform.position - transform.parent.right * .48f;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                playerController = other.GetComponentInParent<PlayerController>();
                if (playerController == null)
                    return;
                sounds.audioMixer.GetFloat(Utilities.volumeMixerName, out volume);
                sounds.audioMixer.SetFloat(Utilities.volumeMixerName, -80);
                Time.timeScale = 0;
                bool isHorizontal = IsHorizontal();
                var exitPosition = GetExitPosition();
                var newPosition = TeleportPlayer(exitPosition, isHorizontal);
                playerController.OnWarpEnter();
                FadeAnimationWorld.instance.StartFadeIn(
                    () =>
                    {
                        FindObjectOfType<ScenarioInstantiator>().LoadScenario(nextzone);
                        GameEvents.instance.DoorEnter(camSlide.position, FadeOut, isHorizontal);
                        playerController.SetPosition(newPosition);
                    }
                );
            }
        }
        Vector2 TeleportPlayer(Vector2 exitPosition, bool isHorizontal)
        {
            float xPosition = exitPosition.x;
            float yPosition = playerController.transform.position.y;
            if (!isHorizontal)
            {
                float zRotation = transform.parent.eulerAngles.z;
                if (zRotation > 180f) zRotation -= 360f;
                float sign = Mathf.Sign(zRotation);
                xPosition = playerController.transform.position.x;
                yPosition = sign > 0 ? exitPosition.y - .3f : exitPosition.y;
            }
            return new(xPosition, yPosition);
        }
        private void FadeOut()
        {
            FadeAnimationWorld.instance.StartFadeOut(
                () =>
                {
                    Time.timeScale = 1;
                    sounds.audioMixer.SetFloat(Utilities.volumeMixerName, volume);
                    playerController.OnWarpExit();
                    GameEvents.instance.CameraSlideCompleted();
                }
            );
        }
    }
}