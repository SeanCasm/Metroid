using MetroidDX.Events;
using UnityEngine;

namespace MetroidDX.Audio
{
    public class GameplayMusic : GameMusic
    {
        public static GameplayMusic current;

        [SerializeField] AudioClip deathMusic, bossTrack;
        private bool halfVolume;
        private void Awake()
        {
            current = this;
        }
        private void OnEnable()
        {
            if (PlayerEvents.current != null)
                PlayerEvents.current.OnPlayerDeathStart += DeathMusic;
        }
        private void OnDisable()
        {
            if (PlayerEvents.current != null)
                PlayerEvents.current.OnPlayerDeathStart -= DeathMusic;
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
            Stop();
            audioSource.loop = false;
            audioSource.clip = deathMusic;
            audioSource.Play();
        }
        public void RestoreVolume()
        {
            audioSource.volume = audioSource.volume * 2;
            halfVolume = false;
        }
        public void PlayBossTrack()
        {
            audioSource.loop = true;
            audioSource.clip = bossTrack;
            audioSource.Play();
        }
        public void Play(AudioClip track)
        {
            if (audioSource.clip == null || track.name != audioSource.clip.name)
            {
                audioSource.loop = true;
                audioSource.clip = track;
                audioSource.Play();
            }
        }

    }
}
