using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace MetroidDX.Game.Config
{
    public class AudioSettings : Settings
    {
        [SerializeField, Range(0.0001f, 1f)] float initialVolumeLevel = .6f, initialMusicLevel = .3f;
        [SerializeField]
        Slider soundSlider, musicSlider;
        [SerializeField] AudioMixer audioMixer, musicMixer;
        [SerializeField] AudioSource soundSource, musicSource;
        private float volumeLevel, musicLevel;
        protected override void Start()
        {
            soundSource.ignoreListenerPause = true;
            musicSource.ignoreListenerPause = true;
            Load();
        }
        #region Sounds volume
        float Log10(float value) => Mathf.Log10(value) * 20;
        public void SetEffectsVolume(float volume)
        {
            float newVol = Mathf.Log10(volume) * 20;
            audioMixer.SetFloat(Utilities.volumeMixerName, volumeLevel = newVol);
            PlayerPrefs.SetFloat(Utilities.volumeMixerName, volume);
            soundSource.Play();
        }
        public void SetEffectsVolume(bool mute)
        {
            if (mute) audioMixer.SetFloat(Utilities.volumeMixerName, -80);
            else audioMixer.SetFloat(Utilities.volumeMixerName, volumeLevel);
        }
        #endregion
        public void SetMusicVolume(bool decrease)
        {
            if (decrease) musicMixer.SetFloat(Utilities.musicMixerVolume, -40);
            else musicMixer.SetFloat(Utilities.musicMixerVolume, musicLevel);
        }
        public void SetMusicVolume(float volume)
        {
            float newVol = Mathf.Log10(volume) * 20;
            musicMixer.SetFloat(Utilities.musicMixerVolume, musicLevel = newVol);
            PlayerPrefs.SetFloat(Utilities.musicMixerVolume, volume);
            musicSource.Play();
        }
        #region UI
        public override void Reset()
        {
            RemovePrefs();
            DefaultSound();
            DefaultMusic();
        }
        #endregion
        protected override void Load()
        {
            if (PlayerPrefs.HasKey(Utilities.volumeMixerName))
            {
                volumeLevel = PlayerPrefs.GetFloat(Utilities.volumeMixerName);
                audioMixer.SetFloat(Utilities.volumeMixerName, Log10(volumeLevel));
                soundSlider.value = volumeLevel;
            }
            else DefaultSound();

            if (PlayerPrefs.HasKey(Utilities.musicMixerVolume))
            {
                musicLevel = PlayerPrefs.GetFloat(Utilities.musicMixerVolume);
                musicMixer.SetFloat(Utilities.musicMixerVolume, Log10(musicLevel));
                musicSlider.value = musicLevel;
            }
            else DefaultMusic();
        }
        void RemovePrefs()
        {
            PlayerPrefs.DeleteKey(Utilities.volumeMixerName);
            PlayerPrefs.DeleteKey(Utilities.musicMixerVolume);
        }
        void DefaultSound()
        {
            volumeLevel = initialVolumeLevel;
            soundSlider.value = initialVolumeLevel;
            audioMixer.SetFloat(Utilities.volumeMixerName, Log10(initialVolumeLevel));
        }
        void DefaultMusic()
        {
            musicLevel = initialMusicLevel;
            musicSlider.value = initialMusicLevel;
            musicMixer.SetFloat(Utilities.musicMixerVolume, Log10(initialMusicLevel));
        }
    }
}