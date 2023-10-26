using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;


namespace MetroidDX.Audio
{
    public class GlobalSounds : MonoBehaviour
    {
        public static GlobalSounds current;
        [SerializeField] AudioMixer soundEffectsMixer;
        private AudioSource audioSource;
        private const string playerVol = "Player vol";
        private const string soundVolume = "SE volume";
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
        public void Mute()
        {
            soundEffectsMixer.SetFloat(playerVol, -80);
        }
        public void Unmute()
        {
            soundEffectsMixer.GetFloat(soundVolume, out float vol);
            soundEffectsMixer.SetFloat(playerVol, vol);
        }
    }
}