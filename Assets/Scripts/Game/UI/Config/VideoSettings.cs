using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;

namespace MetroidDX.Game.Config
{
    public class VideoSettings : Settings
    {
        [SerializeField]
        Slider qualitySlider;
        [SerializeField] ToggleOnOff fullscreenToggle;
        [SerializeField] RenderPipelineAsset[] qualityLevels;
        private const string fullScreen = "fullScreen";
        private const string qualityString = "quality";
        protected override void Start()
        {
            Load();
        }
        public void SetQuality(float quality)
        {
            int q = (int)quality;
            QualitySettings.SetQualityLevel(q);
            QualitySettings.renderPipeline = qualityLevels[q];
            PlayerPrefs.SetInt(qualityString, q);
        }
        protected override void Load()
        {
            if (PlayerPrefs.HasKey(qualityString))
            {
                int q = PlayerPrefs.GetInt(qualityString);
                QualitySettings.SetQualityLevel(q);
                QualitySettings.renderPipeline = qualityLevels[q];
                qualitySlider.value = q;
            }
            else DefaultQuality();

            if (PlayerPrefs.HasKey(fullScreen))
            {
                fullscreenToggle.ToggleValue(PlayerPrefs.GetString(fullScreen).Equals("true"));
                Screen.fullScreen = fullscreenToggle.isOn;
            }
            else DefaultScreen();
        }
        #region UI
        public void SetFullScreen()
        {
            bool toggleOn = !fullscreenToggle.isOn;
            Screen.fullScreen = toggleOn;
            fullscreenToggle.ToggleValue(toggleOn);
            PlayerPrefs.SetString(fullScreen, toggleOn.ToString().ToLower());
        }
        public override void Reset()
        {
            RemovePrefs();
            DefaultQuality();
            DefaultScreen();
        }
        #endregion

        void RemovePrefs()
        {
            PlayerPrefs.DeleteKey(fullScreen);
            PlayerPrefs.DeleteKey(qualityString);
        }
        void DefaultQuality()
        {
            print("DEFAULT");
            QualitySettings.SetQualityLevel(2);
            QualitySettings.renderPipeline = qualityLevels[2];
            qualitySlider.value = 2;
        }
        void DefaultScreen()
        {
            Screen.fullScreen = true;
            fullscreenToggle.ToggleValue(true);
        }
    }
}