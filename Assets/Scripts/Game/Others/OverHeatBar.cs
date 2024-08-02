using System.Collections;
using MetroidDX.Events;
using MetroidDX.GameInput;
using UnityEngine;
namespace MetroidDX.Game.UI
{
    public class OverHeatBar : MonoBehaviour
    {
        [SerializeField] float resizeHorBarOverTime, maxBarSize;
        private RectTransform progressHeatBar;
        public bool IsOverheated { get; private set; }
        Coroutine heatDecreaser;

        #region Unity methods
        void Awake()
        {
            progressHeatBar = GetComponent<RectTransform>();
        }
        private void OnEnable()
        {
            GameEvents.instance.OverheatIndicatorUpdate += AddHeatPoints;
        }
        private void OnDisable()
        {
            GameEvents.instance.OverheatIndicatorUpdate -= AddHeatPoints;
        }
        IEnumerator DecreaseHeat()
        {
            yield return new WaitForSeconds(1f);
            while (progressHeatBar.sizeDelta.x > 0)
            {
                yield return new WaitForSeconds(0.1f);
                progressHeatBar.sizeDelta = new Vector2(progressHeatBar.sizeDelta.x - resizeHorBarOverTime, progressHeatBar.sizeDelta.y);
            }
            progressHeatBar.sizeDelta = new Vector2(0, progressHeatBar.sizeDelta.y);
            if (IsOverheated)
                HandCannonInput.instance.SetFire(true);
            IsOverheated = false;
        }
        #endregion
        public void AddHeatPoints(float heatPointsAmount)
        {
            if (!IsOverheated)
            {
                if (heatDecreaser != null)
                    StopCoroutine(heatDecreaser);
                heatDecreaser = StartCoroutine(DecreaseHeat());
                progressHeatBar.sizeDelta = new Vector2(progressHeatBar.sizeDelta.x + heatPointsAmount, progressHeatBar.sizeDelta.y);
                if (progressHeatBar.sizeDelta.x >= maxBarSize && !IsOverheated)
                {
                    HandCannonInput.instance.SetFire(false);
                    progressHeatBar.sizeDelta = new Vector2(maxBarSize, progressHeatBar.sizeDelta.y);
                    IsOverheated = true;
                }
            }
        }
        public void ResetHeatBar() => progressHeatBar.sizeDelta = new Vector2(0, progressHeatBar.sizeDelta.y);
    }
}