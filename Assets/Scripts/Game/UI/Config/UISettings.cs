using UnityEngine;
using UnityEngine.UI;

namespace MetroidDX.Game.Config
{
    public class UISettings : Settings
    {
        [SerializeField] Slider scaleSlider;
        [SerializeField] RectTransform mapLegendPanel;
        int defaultScaleOption = 1;
        int currentScaleOption = 1;
        protected override void Start()
        {
            Load();
        }
        public override void Reset()
        {
            PlayerPrefs.SetInt("mapScaleSlider", defaultScaleOption);
            scaleSlider.value = defaultScaleOption;
        }

        protected override void Load()
        {
            currentScaleOption = PlayerPrefs.GetInt("mapScaleSlider", defaultScaleOption);
            scaleSlider.value = currentScaleOption;
            SetLegendPanelScale(currentScaleOption);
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
        public void SetLegendPanelScaleFromSlider(float scaleOption)
        {
            int optionInteger = Mathf.RoundToInt(scaleOption);
            SetLegendPanelScale(optionInteger);
            PlayerPrefs.SetInt("mapScaleSlider", optionInteger);
        }
    }
}