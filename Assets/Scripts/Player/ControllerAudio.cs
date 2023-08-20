using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Player.Audio
{
    public class ControllerAudio : MonoBehaviour
    {
        [SerializeField] AudioClip morphJump;
        [SerializeField] AudioClip stepClip, landClip;

        AudioSource audioSource;
        private void Start()
        {
            audioSource = GetComponent<AudioSource>();
        }
        public void PlayMorphJump()
        {
            audioSource.loop = false;
            audioSource.clip = morphJump;
            audioSource.Play();
        }
        private void PlayStep()
        {
            audioSource.loop = false;
            audioSource.clip = stepClip;
            audioSource.Play();
        }
        public void PlayLand()
        {
            StartCoroutine(nameof(PlayLandingClipDelayed));
        }
        private IEnumerator PlayLandingClipDelayed()
        {
            yield return new WaitForSeconds(.1f);
            audioSource.loop = false;
            audioSource.clip = landClip;
            audioSource.Play();
        }
    }
}
