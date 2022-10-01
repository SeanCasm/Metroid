using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Player.Audio
{
    public class ControllerAudio : MonoBehaviour
    {
        [SerializeField] AudioClip morphJump;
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
    }
}
