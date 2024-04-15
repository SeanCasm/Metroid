using UnityEngine;
using UnityEngine.UI;

namespace MetroidDX.Game.UI
{
    public class KeyboardScroll : MonoBehaviour
    {
        [SerializeField] ScrollRect scrollRect;
        RectTransform selectedButton;
        float prevPosition = 0;
        float steps;

        private void Start()
        {
            steps = 1.0f / (float)scrollRect.content.childCount;
            scrollRect.verticalNormalizedPosition = 1;
        }

        void Update()
        {
            if (selectedButton == null)
            {
                return;
            }

            if (prevPosition != selectedButton.localPosition.y)
            {
                float selectedButtonPosY = selectedButton.localPosition.y;

                float increment;
                if (prevPosition <= selectedButtonPosY)
                {
                    increment = steps;
                }
                else
                {
                    increment = -steps;
                }

                scrollRect.verticalNormalizedPosition += increment;
                scrollRect.verticalNormalizedPosition = Mathf.Clamp01(scrollRect.verticalNormalizedPosition);

                prevPosition = selectedButtonPosY;
            }
        }
        #region UI
        public void ResetVerticalPosition() => scrollRect.verticalNormalizedPosition = 1;
        #endregion
        public void SetSelectedButton(RectTransform buttonRectTransform)
        {
            selectedButton = buttonRectTransform;
        }
    }
}