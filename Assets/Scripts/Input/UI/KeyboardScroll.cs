using UnityEngine;
using UnityEngine.UI;

namespace MetroidDX.Game.UI
{
    public class KeyboardScroll : MonoBehaviour
    {
        [SerializeField] ScrollRect scrollRect;
        float steps;
        private void Start()
        {
            steps = 1.0f / (float)(scrollRect.content.childCount - 1);
            scrollRect.verticalNormalizedPosition = 1;
        }
        #region UI
        public void ResetVerticalPosition() => scrollRect.verticalNormalizedPosition = 1;
        #endregion
        public void UpdateVerticalPosition(int itemListIndex)
        {
            float normalizedPosition = (scrollRect.content.childCount - 1 - itemListIndex) * steps;
            scrollRect.verticalNormalizedPosition = normalizedPosition;
        }
    }
}