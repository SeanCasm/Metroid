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
        private void PlayLand()
        {
            audioSource.loop = false;
            audioSource.clip = landClip;
            audioSource.Play();
        }
    }
}
