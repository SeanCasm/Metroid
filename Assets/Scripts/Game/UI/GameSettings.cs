using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.Rendering;

public class GameSettings : MonoBehaviour
{
    [SerializeField] AudioMixer audioMixer, musicMixer;
    [SerializeField] float initialVolumeLevel;
    [SerializeField] ToggleOnOff toggleComponent;
    [SerializeField] Slider soundSlider, musicSlider, quality;
    [SerializeField] RenderPipelineAsset[] qualityLevels;
    [SerializeField] AudioSource soundSource, musicSource;
    private float volumeLevel, musicLevel;
    private const string fullScreen = "fullScreen";
    private void Start()
    {
        LoadSettings();

        soundSource.ignoreListenerPause = true;
        musicSource.ignoreListenerPause = true;
        if (PlayerPrefs.HasKey(Utilities.volumeMixerName))
        {
            volumeLevel = PlayerPrefs.GetFloat(Utilities.volumeMixerName);
            audioMixer.SetFloat(Utilities.volumeMixerName, Mathf.Log10(volumeLevel) * 20);
            soundSlider.value = volumeLevel;

        }
        else audioMixer.SetFloat(Utilities.volumeMixerName, Mathf.Log10(initialVolumeLevel) * 20);

        if (PlayerPrefs.HasKey(Utilities.musicMixerVolume))
        {
            musicLevel = PlayerPrefs.GetFloat(Utilities.musicMixerVolume);
            musicMixer.SetFloat(Utilities.musicMixerVolume, Mathf.Log10(musicLevel) * 20);
            musicSlider.value = musicLevel;

        }
        else musicMixer.SetFloat(Utilities.musicMixerVolume, Mathf.Log10(initialVolumeLevel) * 20);
    }
    #region Sounds volume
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
    #region Music volume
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
    #endregion
    #region Quality
    public void SetQuality(float quality)
    {
        int q = (int)quality;
        QualitySettings.SetQualityLevel(q);
        QualitySettings.renderPipeline = qualityLevels[q];
        PlayerPrefs.SetInt("quality", q);
    }
    #endregion
    private void LoadSettings()
    {
        if (PlayerPrefs.HasKey("quality"))
        {
            int q = PlayerPrefs.GetInt("quality");
            QualitySettings.SetQualityLevel(q);
            QualitySettings.renderPipeline = qualityLevels[q];
            quality.value = q;
        }

        if (PlayerPrefs.HasKey(fullScreen))
        {
            toggleComponent.ToggleValue(PlayerPrefs.GetString(fullScreen).Equals("true"));
            Screen.fullScreen = toggleComponent.isOn;
        }
        else
        {
            Screen.fullScreen = true;
            toggleComponent.ToggleValue(true);
        }

    }
    public void SetFullScreen()
    {
        bool toggleOn = !toggleComponent.isOn;
        Screen.fullScreen = toggleOn;
        toggleComponent.ToggleValue(toggleOn);
        PlayerPrefs.SetString(fullScreen, toggleOn.ToString().ToLower());
    }
    public void QuitGame()
    {
        Application.Quit();
    }


}
