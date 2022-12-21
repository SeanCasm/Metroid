using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.Rendering;
using MetroidDX.GameInput;
using MetroidDX.Game.UI;

public class GameSettings : MonoBehaviour
{
    [SerializeField] AudioMixer audioMixer, musicMixer;
    [SerializeField] float initialVolumeLevel;
    [SerializeField] TMPro.TextMeshProUGUI sliderValue;
    [SerializeField] Slider soundSlider, musicSlider, quality;
    [SerializeField] Toggle fullScreen;
    [SerializeField] RenderPipelineAsset[] qualityLevels;
    [SerializeField] TouchpadHandler touchpadHandler;
    [SerializeField] AudioSource soundSource, musicSource;
    private float volumeLevel, musicLevel;
    private const string soundVolume = "SE volume";
    private const string musicVolume = "MU volume";
    private void Start()
    {
        LoadSettings();
        if (PlayerPrefs.HasKey("fullscreen"))
        {
            bool fullScreen = PlayerPrefs.GetString("fullscreen") == "true";
            SetFullScreen(fullScreen);
            Screen.SetResolution(800, 600, fullScreen);
        }
        else
        {
            Screen.SetResolution(800, 600, false);
            SetFullScreen(false);
        }

        soundSource.ignoreListenerPause = true;
        musicSource.ignoreListenerPause = true;
        GetComponent<AudioSource>().ignoreListenerPause = true;
        if (PlayerPrefs.HasKey(soundVolume))
        {
            volumeLevel = PlayerPrefs.GetFloat(soundVolume);
            audioMixer.SetFloat(soundVolume, Mathf.Log10(volumeLevel) * 20);
            soundSlider.value = volumeLevel;

        }
        else audioMixer.SetFloat(soundVolume, Mathf.Log10(initialVolumeLevel) * 20);

        if (PlayerPrefs.HasKey(musicVolume))
        {
            musicLevel = PlayerPrefs.GetFloat(musicVolume);
            musicMixer.SetFloat(musicVolume, Mathf.Log10(musicLevel) * 20);
            musicSlider.value = musicLevel;

        }
        else musicMixer.SetFloat(musicVolume, Mathf.Log10(initialVolumeLevel) * 20);
    }
    public void RestoreBindings()
    {
        BaseGameInput.current.ResetBindings();
    }
    #region Sounds volume
    public void SetEffectsVolume(float volume)
    {
        float newVol = Mathf.Log10(volume) * 20;
        audioMixer.SetFloat(soundVolume, volumeLevel = newVol);
        PlayerPrefs.SetFloat(soundVolume, volume);
        soundSource.Play();
    }
    public void SetEffectsVolume(bool mute)
    {
        if (mute) audioMixer.SetFloat(soundVolume, -80);
        else audioMixer.SetFloat(soundVolume, volumeLevel);
    }
    #endregion
    #region Music volume
    public void SetMusicVolume(bool decrease)
    {
        if (decrease) musicMixer.SetFloat(musicVolume, -40);
        else musicMixer.SetFloat(musicVolume, musicLevel);
    }
    public void SetMusicVolume(float volume)
    {
        float newVol = Mathf.Log10(volume) * 20;
        musicMixer.SetFloat(musicVolume, musicLevel = newVol);
        PlayerPrefs.SetFloat(musicVolume, volume);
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

        if (PlayerPrefs.HasKey("fullScreen"))
            fullScreen.isOn = PlayerPrefs.GetString("fullScreen").Equals("true");

    }
    public void SetFullScreen(bool value)
    {
        Screen.fullScreen = value;
        PlayerPrefs.SetString("fullScreen", value.ToString().ToLower());
    }
    public void QuitGame()
    {
        Application.Quit();
    }

}
