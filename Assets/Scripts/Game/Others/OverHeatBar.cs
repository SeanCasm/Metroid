using System;
using System.Collections;
using MetroidDX.GameInput;
using UnityEngine;
namespace MetroidDX.Game.UI
{
    public class OverHeatBar : MonoBehaviour
    {
        [SerializeField] float resizeHorBarOverTime, maxBarSize;
        private RectTransform progressHeatBar;
        public static Func<float, bool> onFire;
        private float minHeatProgress;
        public static bool IsOverheated { get; private set; }
        IEnumerator coroutine;

        #region Unity methods
        void Awake()
        {
            progressHeatBar = GetComponent<RectTransform>();
            minHeatProgress = progressHeatBar.sizeDelta.x;
            coroutine = DecreaseHeat();
        }
        private void OnEnable() => onFire += AddHeatPoints;
        private void OnDisable() => onFire -= AddHeatPoints;
        IEnumerator DecreaseHeat()
        {
            yield return new WaitForSeconds(1f);
            while (progressHeatBar.sizeDelta.x > minHeatProgress)
            {
                yield return new WaitForSeconds(0.1f);
                progressHeatBar.sizeDelta = new Vector2(progressHeatBar.sizeDelta.x - resizeHorBarOverTime, progressHeatBar.sizeDelta.y);
            }
            progressHeatBar.sizeDelta = new Vector2(minHeatProgress, progressHeatBar.sizeDelta.y);
            if (IsOverheated)
                HandCannonInput.instance.SetFire(true);
            IsOverheated = false;
        }
        #endregion

        /// <summary>
        /// Adds hot points to hot progress bar.
        /// </summary>
        /// <param name="heatPointsAmount">total hot points to add to the hot progress bar</param>
        public bool AddHeatPoints(float heatPointsAmount)
        {
            if (!IsOverheated)
            {
                progressHeatBar.sizeDelta = new Vector2(progressHeatBar.sizeDelta.x + heatPointsAmount, progressHeatBar.sizeDelta.y);
                StopCoroutine(coroutine);
                coroutine = DecreaseHeat();
                StartCoroutine(coroutine);
                if (progressHeatBar.sizeDelta.x >= maxBarSize)
                {
                    HandCannonInput.instance.SetFire(false);
                    progressHeatBar.sizeDelta = new Vector2(maxBarSize, progressHeatBar.sizeDelta.y);
                    StartCoroutine(coroutine);
                    return IsOverheated = true;
                }
            }
            return false;
        }

        public void ResetHeatBar() => progressHeatBar.sizeDelta = new Vector2(0, progressHeatBar.sizeDelta.y);
    }
}