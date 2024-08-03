using UnityEngine;
using UnityEngine.UI;

namespace MetroidDX.Game.Config
{
    public class UISettings : Settings
    {
        [SerializeField] Slider scaleSlider, minimapSlider;
        [SerializeField] RectTransform mapLegendPanel, minimapHUD;
        protected override void Start()
        {
            Load();
        }
        public override void Reset()
        {
            PlayerPrefs.SetInt("mapScaleSlider", 1);
            PlayerPrefs.SetInt("minimapScale", 0);
            scaleSlider.value = 1;
            minimapSlider.value = 0;
        }

        protected override void Load()
        {
            int currentScaleOption = PlayerPrefs.GetInt("mapScaleSlider", 1);
            scaleSlider.value = currentScaleOption;
            SetLegendPanelScale(currentScaleOption);

            currentScaleOption = PlayerPrefs.GetInt("minimapScale", 0);
            minimapSlider.value = currentScaleOption;
            SetMinimapScale(currentScaleOption);
        }

        void SetLegendPanelScale(int scaleOption)
        {
            if (mapLegendPanel != null)
                switch (scaleOption)
                {
                    case 0:
                        mapLegendPanel.localScale = Vector2.one * .75f;
                        break;
                    case 1:
                        mapLegendPanel.localScale = Vector2.one * .85f;
                        break;
                    case 2:
                        mapLegendPanel.localScale = Vector2.one;
                        break;
                }
        }
        void SetMinimapScale(int scaleOption)
        {
            if (minimapHUD != null)
                switch (scaleOption)
                {
                    case 0:
                        minimapHUD.localScale = Vector2.one;
                        break;
                    case 1:
                        minimapHUD.localScale = Vector2.one * 1.25f;
                        break;
                    case 2:
                        minimapHUD.localScale = Vector2.one * 1.55f;
                        break;
                }
        }
        public void SetMinimapScaleFromSlider(float scaleOption)
        {
            int optionInteger = Mathf.RoundToInt(scaleOption);
            SetMinimapScale(optionInteger);
            PlayerPrefs.SetInt("minimapScale", optionInteger);
        }
        public void SetLegendPanelScaleFromSlider(float scaleOption)
        {
            int optionInteger = Mathf.RoundToInt(scaleOption);
            SetLegendPanelScale(optionInteger);
            PlayerPrefs.SetInt("mapScaleSlider", optionInteger);
        }
    }
}