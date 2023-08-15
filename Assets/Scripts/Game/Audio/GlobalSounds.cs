using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace MetroidDX.Audio
{
    public class GlobalSounds : MonoBehaviour
    {
        public static GlobalSounds current;
        private AudioSource audioSource;
        void Start()
        {
            current = this;
            audioSource = GetComponent<AudioSource>();
        }
        public void Play(AudioClip impact)
        {
            audioSource.clip = impact;
            audioSource.Play();
        }
    }
}