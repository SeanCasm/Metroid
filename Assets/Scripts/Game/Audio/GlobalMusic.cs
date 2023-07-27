using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Audio
{
    public class GlobalMusic : MonoBehaviour
    {
        public static GlobalMusic current;
        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip deathMusic;
        private bool halfVolume;
        void Start()
        {
            if (current == null)
            {
                current = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                current.audioSource.loop = true;
                Destroy(gameObject);
            }
            audioSource.ignoreListenerPause = true;
        }
        public void HalfVolume()
        {
            if (!halfVolume)
            {
                float currentVol = audioSource.volume;
                audioSource.volume = currentVol / 2;
                halfVolume = true;
            }
        }
        public void DeathMusic()
        {
            audioSource.loop = false;
            audioSource.clip = deathMusic;
            audioSource.Play();
        }
        public void RestoreVolume()
        {
            audioSource.volume = audioSource.volume * 2;
            halfVolume = false;
        }
        public void Play(AudioClip track)
        {

            if (audioSource.clip == null || track.name != audioSource.clip.name)
            {
                audioSource.clip = track;
                audioSource.Play();
            }
        }
        public void Stop()
        {
            if (audioSource.clip != null)
                audioSource.Stop();
        }
    }
}
